using ArchiArk.WebUI.DTOs.TeamMemberDTOs;
using ArchiArk.WebUI.Services.TeamMemberServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _TeamMembersViewComponent(ITeamMemberService teamMemberService) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await SafeViewAsync(async () =>
            {
                var response = await teamMemberService.GetActiveAsync();
                return response.Data ?? new List<ResultTeamMemberDto>();
            }, new List<ResultTeamMemberDto>());
        }
    }
}
