using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.Enums;

namespace ArchiArk.WebUI.DTOs.SocialLinkDTOs
{
    public class UpdateSocialLinkDto : IHasId
    {
        public Guid Id { get; set; }
        public SocialPlatform Platform { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
