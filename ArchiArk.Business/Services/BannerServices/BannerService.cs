using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.BannerDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using ArchiArk.Entity.Entities.Enums;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.BannerServices
{
    public class BannerService(
            IGenericRepository<Banner> bannerRepository,
            IUnitOfWork unitOfWork,
            IValidator<Banner> validator
        ) : IBannerService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateBannerDto createBannerDto)
        {
            var banner = createBannerDto.Adapt<Banner>();
            var validationResult = await validator.ValidateAsync(banner);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await bannerRepository.CreateAsync(banner);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var banner = await bannerRepository.GetByIdAsync(id);
            if (banner is null)
            {
                return BaseResult<object>.Fail("Banner not found.", ErrorType.NotFound);
            }

            bannerRepository.Delete(banner);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultBannerDto>>> GetAllAsync()
        {
            var entities = await bannerRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultBannerDto>>();

            return BaseResult<List<ResultBannerDto>>.Success(mapped);
        }

        public async Task<BaseResult<ResultBannerDto>> GetByIdAsync(Guid id)
        {
            var banner = await bannerRepository.GetByIdAsync(id);

            if (banner is null)
            {
                return BaseResult<ResultBannerDto>.Fail("Banner not found.", ErrorType.NotFound);
            }

            var mapped = banner.Adapt<ResultBannerDto>();

            return BaseResult<ResultBannerDto>.Success(mapped);
        }

        public async Task<BaseResult<List<ResultBannerDto>>> GetActiveAsync(BannerPage? page)
        {
            var entities = await bannerRepository.GetQueryable()
                .Where(x => x.IsActive && (page == null || x.Page == page))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultBannerDto>>.Success(entities.Adapt<List<ResultBannerDto>>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateBannerDto updateBannerDto)
        {
            var banner = await bannerRepository.GetByIdAsync(updateBannerDto.Id);

            if (banner is null)
            {
                return BaseResult<object>.Fail("Banner not found.", ErrorType.NotFound);
            }

            updateBannerDto.Adapt(banner);

            var validationResult = await validator.ValidateAsync(banner);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            bannerRepository.Update(banner);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
