using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.SocialLinkDTOs;

namespace ArchiArk.Business.DTOs.ContactInfoDTOs
{
    public class ResultContactInfoDto : BaseDto
    {
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string FooterAbout { get; set; } = string.Empty;
        public List<ResultSocialLinkDto> SocialLinks { get; set; } = new();
    }
}
