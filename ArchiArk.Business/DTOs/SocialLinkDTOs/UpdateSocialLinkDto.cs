using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Business.DTOs.SocialLinkDTOs
{
    public class UpdateSocialLinkDto
    {
        public Guid Id { get; set; }
        public SocialPlatform Platform { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
