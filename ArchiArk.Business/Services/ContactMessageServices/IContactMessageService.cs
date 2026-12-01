using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ContactMessageDTOs;

namespace ArchiArk.Business.Services.ContactMessageServices
{
    public interface IContactMessageService
    {
        Task<BaseResult<List<ResultContactMessageDto>>> GetAllAsync();
        Task<BaseResult<ResultContactMessageDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateContactMessageDto createContactMessageDto);
        Task<BaseResult<object>> UpdateAsync(UpdateContactMessageDto updateContactMessageDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
        Task<BaseResult<int>> GetUnreadCountAsync();
        Task<BaseResult<object>> MarkReadAsync(Guid id);
    }
}
