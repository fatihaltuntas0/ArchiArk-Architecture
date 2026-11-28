using ArchiArk.WebUI.DTOs.Enums;

namespace ArchiArk.WebUI.DTOs.SocialLinkDTOs
{
    public class ResultSocialLinkDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public SocialPlatform Platform { get; set; }
        public string Url { get; set; } = string.Empty;
        public Guid? TeamMemberId { get; set; }
        public Guid? ContactInfoId { get; set; }
    }
}
