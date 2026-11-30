using ArchiArk.WebUI.DTOs.TestimonialDTOs;
using ArchiArk.WebUI.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeTestimonialsViewComponent(ITestimonialService testimonialService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await testimonialService.GetActiveAsync();
            return View(response.Data ?? new List<ResultTestimonialDto>());
        }
    }
}
