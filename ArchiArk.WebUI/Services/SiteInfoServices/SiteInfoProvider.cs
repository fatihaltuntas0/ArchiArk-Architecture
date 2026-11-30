using ArchiArk.WebUI.Services.ContactInfoServices;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using Microsoft.Extensions.Caching.Memory;

namespace ArchiArk.WebUI.Services.SiteInfoServices
{
    public class SiteInfoProvider(
        IContactInfoService contactInfoService,
        IProjectCategoryServices projectCategoryServices,
        IMemoryCache cache,
        ILogger<SiteInfoProvider> logger) : ISiteInfoProvider
    {
        private const string CacheKey = "site-info";

        public async Task<SiteInfoViewModel> GetAsync()
        {
            if (cache.TryGetValue(CacheKey, out SiteInfoViewModel? cached) && cached is not null)
                return cached;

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
                logger.LogWarning(ex, "Site info could not be loaded from the API, layout falls back to empty data");
                // Network errors, timeouts (TaskCanceledException) and bad bodies (JsonException):
                // the layout must still render, so fall back to empty members.
                model = new SiteInfoViewModel();
                ok = false;
            }

            // A failed API call is never cached, so the next request retries.
            if (ok)
                cache.Set(CacheKey, model, TimeSpan.FromMinutes(5));

            return model;
        }
    }
}
