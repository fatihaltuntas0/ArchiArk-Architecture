using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ContactInfoDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.ContactInfoServices
{
    public class ContactInfoService(
            IGenericRepository<ContactInfo> contactInfoRepository,
            IGenericRepository<SocialLink> socialLinkRepository,
            IUnitOfWork unitOfWork,
            IValidator<ContactInfo> validator
        ) : IContactInfoService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateContactInfoDto createContactInfoDto)
        {
            var contactInfo = createContactInfoDto.Adapt<ContactInfo>();
            var validationResult = await validator.ValidateAsync(contactInfo);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await contactInfoRepository.CreateAsync(contactInfo);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var contactInfo = await contactInfoRepository.GetByIdAsync(id);
            if (contactInfo is null)
            {
                return BaseResult<object>.Fail("Contact info not found.", ErrorType.NotFound);
            }

            // Cascade the soft delete by hand: the DB never removes rows, so its cascade rules never fire.
            // Children are deleted before the parent so EF does not null their foreign key.
            var socialLinks = await socialLinkRepository.GetQueryable().Where(x => x.ContactInfoId == id).ToListAsync();
            foreach (var socialLink in socialLinks)
            {
                socialLinkRepository.Delete(socialLink);
            }

            contactInfoRepository.Delete(contactInfo);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultContactInfoDto>>> GetAllAsync()
        {
            var entities = await contactInfoRepository.GetQueryable()
                .Include(x => x.SocialLinks)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultContactInfoDto>>.Success(entities.Adapt<List<ResultContactInfoDto>>());
        }

        public async Task<BaseResult<ResultContactInfoDto>> GetByIdAsync(Guid id)
        {
            var contactInfo = await contactInfoRepository.GetQueryable()
                .Include(x => x.SocialLinks)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (contactInfo is null)
            {
                return BaseResult<ResultContactInfoDto>.Fail("Contact info not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultContactInfoDto>.Success(contactInfo.Adapt<ResultContactInfoDto>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateContactInfoDto updateContactInfoDto)
        {
            var contactInfo = await contactInfoRepository.GetByIdAsync(updateContactInfoDto.Id);

            if (contactInfo is null)
            {
                return BaseResult<object>.Fail("Contact info not found.", ErrorType.NotFound);
            }

            updateContactInfoDto.Adapt(contactInfo);

            var validationResult = await validator.ValidateAsync(contactInfo);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            contactInfoRepository.Update(contactInfo);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
