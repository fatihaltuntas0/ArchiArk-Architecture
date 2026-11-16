using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.AboutUsDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.AboutUsServices
{
    public class AboutUsService(
            IGenericRepository<AboutUs> aboutUsRepository,
            IUnitOfWork unitOfWork,
            IValidator<AboutUs> validator
        ) : IAboutUsService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateAboutUsDto createAboutUsDto)
        {
            var aboutUs = createAboutUsDto.Adapt<AboutUs>();
            var validationResult = await validator.ValidateAsync(aboutUs);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await aboutUsRepository.GetQueryable().AnyAsync(x => x.Section == aboutUs.Section))
            {
                return BaseResult<object>.Fail("Bu bölüm için zaten bir kayıt var.", ErrorType.Conflict);
            }

            await aboutUsRepository.CreateAsync(aboutUs);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var aboutUs = await aboutUsRepository.GetByIdAsync(id);

            if(aboutUs is null)
            {
                return BaseResult<object>.Fail("About us not found.", ErrorType.NotFound);
            }

            aboutUsRepository.Delete(aboutUs);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultAboutUsDto>>> GetAllAsync()
        {
            var aboutUs = await aboutUsRepository.GetAllAsync();
            var mappedAboutUs = aboutUs.Adapt<List<ResultAboutUsDto>>();

            return BaseResult<List<ResultAboutUsDto>>.Success(mappedAboutUs);
        }

        public async Task<BaseResult<ResultAboutUsDto>> GetByIdAsync(Guid id)
        {
            var aboutUs = await aboutUsRepository.GetByIdAsync(id);

            if(aboutUs is null)
            {
                return BaseResult<ResultAboutUsDto>.Fail("About us not found.", ErrorType.NotFound);
            }

            var mappedAboutUs = aboutUs.Adapt<ResultAboutUsDto>();

            return BaseResult<ResultAboutUsDto>.Success(mappedAboutUs);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateAboutUsDto updateAboutUsDto)
        {
            var aboutUs = await aboutUsRepository.GetByIdAsync(updateAboutUsDto.Id);

            if(aboutUs is null)
            {
                return BaseResult<object>.Fail("About us not found.", ErrorType.NotFound);
            }

            updateAboutUsDto.Adapt(aboutUs);

            var validationResult = await validator.ValidateAsync(aboutUs);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await aboutUsRepository.GetQueryable().AnyAsync(x => x.Section == aboutUs.Section && x.Id != aboutUs.Id))
            {
                return BaseResult<object>.Fail("Bu bölüm için zaten bir kayıt var.", ErrorType.Conflict);
            }

            aboutUsRepository.Update(aboutUs);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
