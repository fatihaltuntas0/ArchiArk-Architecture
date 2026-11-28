using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Services.BannerServices;
using ArchiArk.WebUI.Services.CommentServices;
using ArchiArk.WebUI.Services.ContactMessageServices;
using ArchiArk.WebUI.Services.NewsServices;
using ArchiArk.WebUI.Services.ProjectServices;
using ArchiArk.WebUI.Services.ServicesServices;
using ArchiArk.WebUI.Services.TeamMemberServices;
using ArchiArk.WebUI.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController(
        IProjectService projectService,
        INewsService newsService,
        IServicesServices servicesService,
        ITeamMemberService teamMemberService,
        ITestimonialService testimonialService,
        IBannerService bannerService,
        IContactMessageService contactMessageService,
        ICommentService commentService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            // Independent API calls run in parallel
            var projects = projectService.GetAllAsync();
            var news = newsService.GetAllAsync();
            var services = servicesService.GetAllAsync();
            var team = teamMemberService.GetAllAsync();
            var testimonials = testimonialService.GetAllAsync();
            var banners = bannerService.GetAllAsync();
            var messages = contactMessageService.GetAllAsync();
            var comments = commentService.GetAllAsync();

            await Task.WhenAll(projects, news, services, team, testimonials, banners, messages, comments);

            var allMessages = messages.Result.Data ?? [];
            var allComments = comments.Result.Data ?? [];

            var model = new DashboardViewModel
            {
                ProjectCount = projects.Result.Data?.Count ?? 0,
                NewsCount = news.Result.Data?.Count ?? 0,
                ServiceCount = services.Result.Data?.Count ?? 0,
                TeamMemberCount = team.Result.Data?.Count ?? 0,
                TestimonialCount = testimonials.Result.Data?.Count ?? 0,
                BannerCount = banners.Result.Data?.Count ?? 0,
                MessageCount = allMessages.Count,
                CommentCount = allComments.Count,
                LatestMessages = allMessages.OrderByDescending(x => x.CreatedAt).Take(5).ToList(),
                LatestComments = allComments.OrderByDescending(x => x.CreatedAt).Take(5).ToList()
            };

            return View(model);
        }
    }
}
