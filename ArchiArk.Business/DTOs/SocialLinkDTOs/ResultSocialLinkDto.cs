using ArchiArk.Business.Base;
using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Business.DTOs.SocialLinkDTOs
{
    public class ResultSocialLinkDto : BaseDto
    {
        public SocialPlatform Platform { get; set; }
        public string Url { get; set; } = string.Empty;
        public Guid? TeamMemberId { get; set; }
        public Guid? ContactInfoId { get; set; }
    }
}
