using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.TestimonialDTOs;
using ArchiArk.WebUI.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TestimonialController(ITestimonialService service) : CrudController<ResultTestimonialDto, CreateTestimonialDto, UpdateTestimonialDto>(service)
    {
    }
}
