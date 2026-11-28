using ArchiArk.WebUI.DTOs.SocialLinkDTOs;

namespace ArchiArk.WebUI.DTOs.ContactInfoDTOs
{
    public class ResultContactInfoDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string FooterAbout { get; set; } = string.Empty;
        public List<ResultSocialLinkDto> SocialLinks { get; set; } = new();
    }
}
