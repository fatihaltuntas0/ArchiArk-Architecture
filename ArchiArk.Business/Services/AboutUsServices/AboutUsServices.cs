using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.AboutDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using Mapster;

namespace ArchiArk.Business.Services.AboutUsServices
{
    public class AboutUsServices(IGenericRepository<AboutUs> aboutUsRepository, IUnitOfWork unitOfWork) : IAboutUsServices
    {
        public async Task<BaseResult<object>> CreateAsync(CreateAboutUsDto createAboutUsDto)
        {
            var aboutUs = createAboutUsDto.Adapt<AboutUs>();
            await aboutUsRepository.CreateAsync(aboutUs);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success(aboutUs) : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var aboutUs = await aboutUsRepository.GetByIdAsync(id);

            if(aboutUs is null)
            {
                return BaseResult<object>.Fail("About not found", ErrorType.NotFound);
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
                return BaseResult<ResultAboutUsDto>.Fail("About not found", ErrorType.NotFound);
            }

            var mappedAboutUs = aboutUs.Adapt<ResultAboutUsDto>();

            return BaseResult<ResultAboutUsDto>.Success(mappedAboutUs);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateAboutUsDto updateAboutUsDto)
        {
            var aboutUs = await aboutUsRepository.GetByIdAsync(updateAboutUsDto.Id);

            if(aboutUs is null)
            {
                return BaseResult<object>.Fail("About not found.", ErrorType.NotFound);
            }

            updateAboutUsDto.Adapt(aboutUs);
            aboutUsRepository.Update(aboutUs);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
