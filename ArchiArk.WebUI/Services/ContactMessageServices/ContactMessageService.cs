using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ContactMessageDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.ContactMessageServices
{
    public class ContactMessageService(HttpClient client, IFileService fileService)
        : CrudService<ResultContactMessageDto, CreateContactMessageDto, UpdateContactMessageDto>(client, fileService, "contactmessages"), IContactMessageService
    {
    }
}
