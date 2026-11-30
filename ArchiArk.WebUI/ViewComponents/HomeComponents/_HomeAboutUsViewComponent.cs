using ArchiArk.WebUI.DTOs.AboutUsDTOs;
using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Services.AboutUsServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeAboutUsViewComponent(IAboutUsService aboutService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await aboutService.GetAllAsync();
            var all = response.Data ?? new List<ResultAboutUsDto>();

            // Pick by Section (not by list position): each block keeps its own layout,
            // and a missing record simply hides that block.
            var model = new HomeAboutViewModel
            {
                Intro = all.FirstOrDefault(x => x.Section == AboutSection.HomeIntro),
                Modern = all.FirstOrDefault(x => x.Section == AboutSection.HomeModern)
            };
            return View(model);
        }
    }
}
