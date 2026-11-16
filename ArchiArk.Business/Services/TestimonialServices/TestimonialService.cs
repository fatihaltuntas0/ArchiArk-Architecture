using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TestimonialDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.TestimonialServices
{
    public class TestimonialService(
            IGenericRepository<Testimonial> testimonialRepository,
            IUnitOfWork unitOfWork,
            IValidator<Testimonial> validator
        ) : ITestimonialService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateTestimonialDto createTestimonialDto)
        {
            var testimonial = createTestimonialDto.Adapt<Testimonial>();
            var validationResult = await validator.ValidateAsync(testimonial);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await testimonialRepository.CreateAsync(testimonial);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var testimonial = await testimonialRepository.GetByIdAsync(id);
            if (testimonial is null)
            {
                return BaseResult<object>.Fail("Testimonial not found.", ErrorType.NotFound);
            }

            testimonialRepository.Delete(testimonial);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultTestimonialDto>>> GetAllAsync()
        {
            var entities = await testimonialRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultTestimonialDto>>();

            return BaseResult<List<ResultTestimonialDto>>.Success(mapped);
        }

        public async Task<BaseResult<ResultTestimonialDto>> GetByIdAsync(Guid id)
        {
            var testimonial = await testimonialRepository.GetByIdAsync(id);

            if (testimonial is null)
            {
                return BaseResult<ResultTestimonialDto>.Fail("Testimonial not found.", ErrorType.NotFound);
            }

            var mapped = testimonial.Adapt<ResultTestimonialDto>();

            return BaseResult<ResultTestimonialDto>.Success(mapped);
        }

        public async Task<BaseResult<List<ResultTestimonialDto>>> GetActiveAsync()
        {
            var entities = await testimonialRepository.GetQueryable()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultTestimonialDto>>.Success(entities.Adapt<List<ResultTestimonialDto>>());
        }
        public async Task<BaseResult<object>> UpdateAsync(UpdateTestimonialDto updateTestimonialDto)
        {
            var testimonial = await testimonialRepository.GetByIdAsync(updateTestimonialDto.Id);

            if (testimonial is null)
            {
                return BaseResult<object>.Fail("Testimonial not found.", ErrorType.NotFound);
            }

            updateTestimonialDto.Adapt(testimonial);

            var validationResult = await validator.ValidateAsync(testimonial);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            testimonialRepository.Update(testimonial);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
