using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TestimonialDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.TestimonialServices
{
    public class TestimonialService(HttpClient client, IFileService fileService)
        : CrudService<ResultTestimonialDto, CreateTestimonialDto, UpdateTestimonialDto>(client, fileService, "testimonials"), ITestimonialService
    {
    }
}
