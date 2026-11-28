using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.ContactInfoDTOs
{
    public class UpdateContactInfoDto : IHasId
    {
        public Guid Id { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string FooterAbout { get; set; } = string.Empty;
    }
}
