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
            var baseUrl = new Uri(configuration.GetSection(nameof(ApiOptions)).Get<ApiOptions>().BaseUrl);

            AddApiClient<ICategoryService, CategoryService>(services, baseUrl);
            AddApiClient<ITagService, TagService>(services, baseUrl);
            AddApiClient<IProjectCategoryServices, ProjectCategoryServices>(services, baseUrl);
            AddApiClient<IServicesServices, ServicesServices>(services, baseUrl);
            AddApiClient<IBannerService, BannerService>(services, baseUrl);
            AddApiClient<ITestimonialService, TestimonialService>(services, baseUrl);
            AddApiClient<IAboutUsService, AboutUsService>(services, baseUrl);
            AddApiClient<ITeamMemberService, TeamMemberService>(services, baseUrl);
            AddApiClient<IContactInfoService, ContactInfoService>(services, baseUrl);
            AddApiClient<IContactMessageService, ContactMessageService>(services, baseUrl);
            AddApiClient<INewsService, NewsService>(services, baseUrl);
            AddApiClient<ICommentService, CommentService>(services, baseUrl);
            AddApiClient<ISocialLinkService, SocialLinkService>(services, baseUrl);
            AddApiClient<IProjectService, ProjectService>(services, baseUrl);
            AddApiClient<IFileService, FileService>(services, baseUrl);
            AddApiClient<IUserService, UserService>(services, baseUrl);
            AddApiClient<IRoleService, RoleService>(services, baseUrl);
        }

        // Her servis kendi typed HttpClient'ını alır; BaseAddress tek yerden verilir.
        private static void AddApiClient<TInterface, TImplementation>(IServiceCollection services, Uri baseUrl)
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddHttpClient<TInterface, TImplementation>(client => client.BaseAddress = baseUrl)
                .AddHttpMessageHandler<TokenHandler>();
        }
    }
}
