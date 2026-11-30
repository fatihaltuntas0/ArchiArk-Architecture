using ArchiArk.WebUI.DTOs.TestimonialDTOs;
using ArchiArk.WebUI.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeTestimonialsViewComponent(ITestimonialService testimonialService) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await SafeViewAsync(async () =>
            {
                var response = await testimonialService.GetActiveAsync();
                return response.Data ?? new List<ResultTestimonialDto>();
            }, new List<ResultTestimonialDto>());
        }
    }
}
