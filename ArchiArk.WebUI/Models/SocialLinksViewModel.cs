using ArchiArk.WebUI.DTOs.SocialLinkDTOs;

namespace ArchiArk.WebUI.Models
{
    // Model of the _SocialLinks partial: the owner of the links (team member / contact info) and the existing links
    public class SocialLinksViewModel
    {
        public Guid OwnerId { get; set; }

        // "TeamMember" or "ContactInfo"
        public string OwnerKind { get; set; }

        // Controller to return to after the operation (its Edit page)
        public string ReturnController { get; set; }

        public List<ResultSocialLinkDto> Links { get; set; } = new();
    }
}
