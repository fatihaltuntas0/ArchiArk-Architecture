using ArchiArk.WebUI.Security;
using ArchiArk.WebUI.Services.CommentServices;
using ArchiArk.WebUI.Services.ContactMessageServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.AdminComponents
{
    // Unread badge of the admin sidebar. kind = "comments" | "messages". Renders nothing when there is nothing unread,
    // and the services return 0 when the API call fails, so the layout never breaks.
    public class _AdminUnreadViewComponent(ICommentService commentService, IContactMessageService contactMessageService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string kind)
        {
            var count = kind switch
            {
                "comments" when UserClaimsPrincipal.Can("Comments.View") => await commentService.GetUnreadCountAsync(),
                "messages" when UserClaimsPrincipal.Can("ContactMessages.View") => await contactMessageService.GetUnreadCountAsync(),
                _ => 0
            };

            return View(count);
        }
    }
}
