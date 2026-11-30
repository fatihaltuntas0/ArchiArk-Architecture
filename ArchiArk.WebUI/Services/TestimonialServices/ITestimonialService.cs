using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TestimonialDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.TestimonialServices
{
    public interface ITestimonialService : ICrudService<ResultTestimonialDto, CreateTestimonialDto, UpdateTestimonialDto>
    {
        Task<BaseResult<List<ResultTestimonialDto>>> GetActiveAsync();
    }
}
