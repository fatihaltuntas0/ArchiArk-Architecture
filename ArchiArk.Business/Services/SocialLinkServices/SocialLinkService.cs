using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.SocialLinkDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.SocialLinkServices
{
    public class SocialLinkService(
            IGenericRepository<SocialLink> socialLinkRepository,
            IGenericRepository<TeamMember> teamMemberRepository,
            IGenericRepository<ContactInfo> contactInfoRepository,
            IUnitOfWork unitOfWork,
            IValidator<SocialLink> validator
        ) : ISocialLinkService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateSocialLinkDto createSocialLinkDto)
        {
            var socialLink = createSocialLinkDto.Adapt<SocialLink>();
            var validationResult = await validator.ValidateAsync(socialLink);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            // The validator guarantees exactly one owner id is set; now check that owner really exists.
            if (socialLink.TeamMemberId is { } teamMemberId && await teamMemberRepository.GetByIdAsync(teamMemberId) is null)
            {
                return BaseResult<object>.Fail("Team member not found.", ErrorType.NotFound);
            }

            if (socialLink.ContactInfoId is { } contactInfoId && await contactInfoRepository.GetByIdAsync(contactInfoId) is null)
            {
                return BaseResult<object>.Fail("Contact info not found.", ErrorType.NotFound);
            }

            await socialLinkRepository.CreateAsync(socialLink);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var socialLink = await socialLinkRepository.GetByIdAsync(id);
            if (socialLink is null)
            {
                return BaseResult<object>.Fail("Social link not found.", ErrorType.NotFound);
            }

            socialLinkRepository.Delete(socialLink);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultSocialLinkDto>>> GetAllAsync()
        {
            var entities = await socialLinkRepository.GetAllAsync();

            return BaseResult<List<ResultSocialLinkDto>>.Success(entities.Adapt<List<ResultSocialLinkDto>>());
        }

        public async Task<BaseResult<ResultSocialLinkDto>> GetByIdAsync(Guid id)
        {
            var socialLink = await socialLinkRepository.GetByIdAsync(id);

            if (socialLink is null)
            {
                return BaseResult<ResultSocialLinkDto>.Fail("Social link not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultSocialLinkDto>.Success(socialLink.Adapt<ResultSocialLinkDto>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateSocialLinkDto updateSocialLinkDto)
        {
            var socialLink = await socialLinkRepository.GetByIdAsync(updateSocialLinkDto.Id);

            if (socialLink is null)
            {
                return BaseResult<object>.Fail("Social link not found.", ErrorType.NotFound);
            }

            updateSocialLinkDto.Adapt(socialLink);

            var validationResult = await validator.ValidateAsync(socialLink);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            socialLinkRepository.Update(socialLink);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
