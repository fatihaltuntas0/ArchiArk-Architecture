using ArchiArk.WebUI.Handlers;
using ArchiArk.WebUI.Options;
using ArchiArk.WebUI.Services.SiteInfoServices;
using ArchiArk.WebUI.Services.TokenServices;

namespace ArchiArk.WebUI.Extensions
{
    public static class ServiceRegistrations
    {
        public static void AddServiceRegistrationsExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ApiOptions>(configuration.GetSection(nameof(ApiOptions)));

            services.AddScoped<ITokenService, TokenService>();

            services.AddTransient<TokenHandler>();

            services.AddScoped<ArchiArk.WebUI.Services.ApiHealth>();
            services.AddMemoryCache();
            services.AddScoped<ArchiArk.WebUI.Filters.PublicApiFailureFilter>();
            services.AddScoped<ISiteInfoProvider, SiteInfoProvider>();
        }
    }
}
