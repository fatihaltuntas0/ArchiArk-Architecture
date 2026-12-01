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
        public async Task<int> GetUnreadCountAsync()
        {
            try
            {
                var response = await client.GetAsync("contactmessages/unread-count");
                var result = await response.ReadBodyAsync<int>();
                return result.IsFailure ? 0 : result.Data;
            }
            catch (Exception) { return 0; }
        }

        public async Task MarkReadAsync(Guid id)
        {
            try { await client.PutAsync($"contactmessages/{id}/read", null); }
            catch (Exception) { /* best effort */ }
        }
    }
}
