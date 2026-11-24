using ArchiArk.WebUI.Services.CategoryServices;

namespace ArchiArk.WebUI.Extensions
{
    public static class HttpClientServices
    {
        
        public static void AddHttpClientServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient<ICategoryService, CategoryService>(options =>
            {
                options.BaseAddress = new Uri("https://localhost:7100/api/");
            });
        }
    }
}
