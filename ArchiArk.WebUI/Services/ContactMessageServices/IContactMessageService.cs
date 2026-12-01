using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ContactMessageDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.ContactMessageServices
{
    public interface IContactMessageService : ICrudService<ResultContactMessageDto, CreateContactMessageDto, UpdateContactMessageDto>
    {
        // Never throws: the sidebar badge must not break an admin page (0 on any failure)
        Task<int> GetUnreadCountAsync();
        // Never throws: a user without the Edit permission just does not mark it
        Task MarkReadAsync(Guid id);
    }
}
