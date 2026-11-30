using ArchiArk.WebUI.Services.ContactInfoServices;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using Microsoft.Extensions.Caching.Memory;

namespace ArchiArk.WebUI.Services.SiteInfoServices
{
    public class SiteInfoProvider(
        IContactInfoService contactInfoService,
        IProjectCategoryServices projectCategoryServices,
        IMemoryCache cache,
        ApiHealth health,
        IHttpContextAccessor httpContextAccessor,
        ILogger<SiteInfoProvider> logger) : ISiteInfoProvider
    {
        private const string CacheKey = "site-info";
        private const string FailedKey = "site-info-failed";

        // The provider is scoped: navbar and footer share ONE load per request.
        private Task<SiteInfoViewModel> _load;

        public Task<SiteInfoViewModel> GetAsync() => _load ??= LoadAsync();

        private async Task<SiteInfoViewModel> LoadAsync()
        {
            if (cache.TryGetValue(CacheKey, out SiteInfoViewModel cached) && cached is not null)
                return cached;

            // Negative cache: after a failure skip the API for a short while so an outage does not cost a timeout per request.
            if (health.Failed || cache.TryGetValue(FailedKey, out _))
                return new SiteInfoViewModel();

            var model = new SiteInfoViewModel();
            var ok = true;

            try
            {
                var contactTask = contactInfoService.GetPublicAsync();
                var categoriesTask = projectCategoryServices.GetAllAsync();
                await Task.WhenAll(contactTask, categoriesTask);

                var contact = contactTask.Result;
                if (contact.IsSuccessful) model.Contact = contact.Data ?? model.Contact;
                else ok = false;

                var categories = categoriesTask.Result;
                if (categories.IsSuccessful) model.ProjectCategories = categories.Data ?? model.ProjectCategories;
                else ok = false;
            }
            catch (Exception ex)
            {
                logger.LogWarning("Site info could not be loaded from the API ({Type}: {Message}), layout falls back to empty data", ex.GetType().Name, ex.Message);
                model = new SiteInfoViewModel();
                ok = false;

                // A visitor who aborted the request must not mark the API as down or blank the shared site info for everyone
                if (ex is TaskCanceledException && httpContextAccessor.HttpContext?.RequestAborted.IsCancellationRequested == true)
                    return model;

                if (ex is HttpRequestException or TaskCanceledException)
                    health.MarkFailed();
            }

            // Success is cached for 5 minutes; failure only for 30 seconds so recovery is quick.
            if (ok)
                cache.Set(CacheKey, model, TimeSpan.FromMinutes(5));
            else
                cache.Set(FailedKey, true, TimeSpan.FromSeconds(30));

            return model;
        }
    }
}
