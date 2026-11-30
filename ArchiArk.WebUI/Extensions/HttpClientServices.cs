using ArchiArk.WebUI.Handlers;
using ArchiArk.WebUI.Options;
using ArchiArk.WebUI.Services.AboutUsServices;
using ArchiArk.WebUI.Services.BannerServices;
using ArchiArk.WebUI.Services.CategoryServices;
using ArchiArk.WebUI.Services.CommentServices;
using ArchiArk.WebUI.Services.ContactInfoServices;
using ArchiArk.WebUI.Services.ContactMessageServices;
using ArchiArk.WebUI.Services.FileServices;
using ArchiArk.WebUI.Services.NewsServices;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using ArchiArk.WebUI.Services.ProjectServices;
using ArchiArk.WebUI.Services.RoleServices;
using ArchiArk.WebUI.Services.ServicesServices;
using ArchiArk.WebUI.Services.SocialLinkServices;
using ArchiArk.WebUI.Services.TagServices;
using ArchiArk.WebUI.Services.TeamMemberServices;
using ArchiArk.WebUI.Services.TestimonialServices;
using ArchiArk.WebUI.Services.UserServices;

namespace ArchiArk.WebUI.Extensions
{
    public static class HttpClientServices
    {
        public static void AddHttpClientServices(this IServiceCollection services, IConfiguration configuration)
        {
            var options = configuration.GetSection(nameof(ApiOptions)).Get<ApiOptions>();
            var baseUrl = new Uri(options.BaseUrl);
            var timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : ApiOptions.DefaultTimeoutSeconds);
            var uploadTimeout = TimeSpan.FromSeconds(options.UploadTimeoutSeconds > 0 ? options.UploadTimeoutSeconds : ApiOptions.DefaultUploadTimeoutSeconds);

            AddApiClient<ICategoryService, CategoryService>(services, baseUrl, timeout);
            AddApiClient<ITagService, TagService>(services, baseUrl, timeout);
            AddApiClient<IProjectCategoryServices, ProjectCategoryServices>(services, baseUrl, timeout);
            AddApiClient<IServicesServices, ServicesServices>(services, baseUrl, timeout);
            AddApiClient<IBannerService, BannerService>(services, baseUrl, timeout);
            AddApiClient<ITestimonialService, TestimonialService>(services, baseUrl, timeout);
            AddApiClient<IAboutUsService, AboutUsService>(services, baseUrl, timeout);
            AddApiClient<ITeamMemberService, TeamMemberService>(services, baseUrl, timeout);
            AddApiClient<IContactInfoService, ContactInfoService>(services, baseUrl, timeout);
            AddApiClient<IContactMessageService, ContactMessageService>(services, baseUrl, timeout);
            AddApiClient<INewsService, NewsService>(services, baseUrl, timeout);
            AddApiClient<ICommentService, CommentService>(services, baseUrl, timeout);
            AddApiClient<ISocialLinkService, SocialLinkService>(services, baseUrl, timeout);
            AddApiClient<IProjectService, ProjectService>(services, baseUrl, timeout);
            AddApiClient<IFileService, FileService>(services, baseUrl, uploadTimeout); // uploads need longer
            AddApiClient<IUserService, UserService>(services, baseUrl, timeout);
            AddApiClient<IRoleService, RoleService>(services, baseUrl, timeout);
        }

        // Her servis kendi typed HttpClient'ını alır; BaseAddress tek yerden verilir.
        private static void AddApiClient<TInterface, TImplementation>(IServiceCollection services, Uri baseUrl, TimeSpan timeout)
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddHttpClient<TInterface, TImplementation>(client =>
            {
                client.BaseAddress = baseUrl;
                client.Timeout = timeout; // one shared timeout so a hung API cannot hang a page forever
            })
                .AddHttpMessageHandler<TokenHandler>();
        }
    }
}
