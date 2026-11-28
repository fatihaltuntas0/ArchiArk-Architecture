using ArchiArk.WebUI.DTOs.SocialLinkDTOs;

namespace ArchiArk.WebUI.DTOs.TeamMemberDTOs
{
    public class ResultTeamMemberDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public List<ResultSocialLinkDto> SocialLinks { get; set; } = new();
    }
}
