using ArchiArk.WebUI.Options;
using ArchiArk.WebUI.Services.CategoryServices;
using ArchiArk.WebUI.Services.FileServices;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using ArchiArk.WebUI.Services.ProjectServices;
using ArchiArk.WebUI.Services.ServicesServices;

namespace ArchiArk.WebUI.Extensions
{
    public static class HttpClientServices
    {
        
        public static void AddHttpClientServices(this IServiceCollection services, IConfiguration configuration)
        {
            var apiOptions = configuration.GetSection(nameof(ApiOptions)).Get<ApiOptions>();

            services.AddHttpClient<ICategoryService, CategoryService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });

            services.AddHttpClient<IProjectService, ProjectService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });

            services.AddHttpClient<IFileService, FileService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });

            services.AddHttpClient<IProjectCategoryServices, ProjectCategoryServices>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });

            services.AddHttpClient<IServicesServices, ServicesServices>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
        }
    }
}
