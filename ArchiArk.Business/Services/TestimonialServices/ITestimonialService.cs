using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TestimonialDTOs;

namespace ArchiArk.Business.Services.TestimonialServices
{
    public interface ITestimonialService
    {
        Task<BaseResult<List<ResultTestimonialDto>>> GetAllAsync();
        Task<BaseResult<ResultTestimonialDto>> GetByIdAsync(Guid id);
        Task<BaseResult<List<ResultTestimonialDto>>> GetActiveAsync();
        Task<BaseResult<object>> CreateAsync(CreateTestimonialDto createTestimonialDto);
        Task<BaseResult<object>> UpdateAsync(UpdateTestimonialDto updateTestimonialDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
