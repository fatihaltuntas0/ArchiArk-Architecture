using ArchiArk.WebUI.Services.ContactInfoServices;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using Microsoft.Extensions.Caching.Memory;

namespace ArchiArk.WebUI.Services.SiteInfoServices
{
    public class SiteInfoProvider(
        IContactInfoService contactInfoService,
        IProjectCategoryServices projectCategoryServices,
        IMemoryCache cache) : ISiteInfoProvider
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
                var contact = await contactInfoService.GetPublicAsync();
                if (contact.IsSuccessful) model.Contact = contact.Data ?? model.Contact;
                else ok = false;

                var categories = await projectCategoryServices.GetAllAsync();
                if (categories.IsSuccessful) model.ProjectCategories = categories.Data ?? model.ProjectCategories;
                else ok = false;
            }
            catch (HttpRequestException)
            {
                ok = false;
            }

            // A failed API call is never cached, so the next request retries.
            if (ok)
                cache.Set(CacheKey, model, TimeSpan.FromMinutes(5));

            return model;
        }
    }
}
