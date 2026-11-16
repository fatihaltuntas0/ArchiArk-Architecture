using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.SocialLinkDTOs;

namespace ArchiArk.Business.DTOs.TeamMemberDTOs
{
    public class ResultTeamMemberDto : BaseDto
    {
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public List<ResultSocialLinkDto> SocialLinks { get; set; } = new();
    }
}
