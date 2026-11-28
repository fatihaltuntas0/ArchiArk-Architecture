using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.ContactMessageDTOs
{
    public class UpdateContactMessageDto : IHasId
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
