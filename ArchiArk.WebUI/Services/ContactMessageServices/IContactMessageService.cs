using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ContactMessageDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.ContactMessageServices
{
    public interface IContactMessageService : ICrudService<ResultContactMessageDto, CreateContactMessageDto, UpdateContactMessageDto>
    {
    }
}
