using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ContactMessageDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.ContactMessageServices
{
    public class ContactMessageService(
            IGenericRepository<ContactMessage> contactMessageRepository, 
            IUnitOfWork unitOfWork, 
            IValidator<ContactMessage> validator
        ) : IContactMessageService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateContactMessageDto createContactMessageDto)
        {
            var contactMessage = createContactMessageDto.Adapt<ContactMessage>();
            var validationResult = await validator.ValidateAsync(contactMessage);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await contactMessageRepository.CreateAsync(contactMessage);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var contactMessage = await contactMessageRepository.GetByIdAsync(id);
            if(contactMessage is null)
            {
                return BaseResult<object>.Fail("Contact message not found.", ErrorType.NotFound);
            }

            contactMessageRepository.Delete(contactMessage);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<int>> GetUnreadCountAsync()
        {
            var count = await contactMessageRepository.GetQueryable().CountAsync(x => !x.IsRead);
            return BaseResult<int>.Success(count);
        }

        // Idempotent: marking an already read message succeeds without a write
        public async Task<BaseResult<object>> MarkReadAsync(Guid id)
        {
            var contactMessage = await contactMessageRepository.GetByIdAsync(id);
            if (contactMessage is null)
            {
                return BaseResult<object>.Fail("Contact message not found.", ErrorType.NotFound);
            }

            if (contactMessage.IsRead) return BaseResult<object>.Success();

            contactMessage.IsRead = true;
            contactMessageRepository.Update(contactMessage);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }

        public async Task<BaseResult<List<ResultContactMessageDto>>> GetAllAsync()
        {
            var contactMessage = await contactMessageRepository.GetAllAsync();
            var mappedContactMessage = contactMessage.Adapt<List<ResultContactMessageDto>>();

            return BaseResult<List<ResultContactMessageDto>>.Success(mappedContactMessage);
        }

        public async Task<BaseResult<ResultContactMessageDto>> GetByIdAsync(Guid id)
        {
            var contactMessage = await contactMessageRepository.GetByIdAsync(id);

            if(contactMessage is null)
            {
                return BaseResult<ResultContactMessageDto>.Fail("Contact message not found.", ErrorType.NotFound);
            }

            var mappedMessage = contactMessage.Adapt<ResultContactMessageDto>();

            return BaseResult<ResultContactMessageDto>.Success(mappedMessage);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateContactMessageDto updateContactMessageDto)
        {

            var contactMessage = await contactMessageRepository.GetByIdAsync(updateContactMessageDto.Id);

            if(contactMessage is null)
            {
                return BaseResult<object>.Fail("Contact message not found.", ErrorType.NotFound);
            }

            updateContactMessageDto.Adapt(contactMessage);

            var validationResult = await validator.ValidateAsync(contactMessage);

            if(!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            contactMessageRepository.Update(contactMessage);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
