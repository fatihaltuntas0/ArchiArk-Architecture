using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.ContactMessageDTOs
{
    public class ResultContactMessageDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
    }
}
