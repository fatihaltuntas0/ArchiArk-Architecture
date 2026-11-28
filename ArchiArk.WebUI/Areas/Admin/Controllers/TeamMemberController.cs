using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.TeamMemberDTOs;
using ArchiArk.WebUI.Services.TeamMemberServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeamMemberController(ITeamMemberService service) : CrudController<ResultTeamMemberDto, CreateTeamMemberDto, UpdateTeamMemberDto>(service)
    {

        // Edit sayfasında sosyal medya bağlantıları ayrı bir kart olarak listelenir
        protected override async Task LoadEditExtrasAsync(Guid id)
        {
            var detail = await service.GetDetailAsync(id);
            ViewBag.SocialLinks = detail.Data?.SocialLinks ?? [];
        }
    }
}
