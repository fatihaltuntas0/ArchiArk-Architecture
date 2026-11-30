using ArchiArk.WebUI.DTOs.TeamMemberDTOs;
using ArchiArk.WebUI.Services.TeamMemberServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _TeamMembersViewComponent(ITeamMemberService teamMemberService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await teamMemberService.GetActiveAsync();
            return View(response.Data ?? new List<ResultTeamMemberDto>());
        }
    }
}
