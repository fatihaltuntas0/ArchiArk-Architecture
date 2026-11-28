using ArchiArk.WebUI.DTOs.Enums;

namespace ArchiArk.WebUI.DTOs.SocialLinkDTOs
{
    public class CreateSocialLinkDto
    {
        public SocialPlatform Platform { get; set; }
        public string Url { get; set; } = string.Empty;
        public Guid? TeamMemberId { get; set; }
        public Guid? ContactInfoId { get; set; }
    }
}
