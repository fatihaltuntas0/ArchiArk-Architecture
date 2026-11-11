using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class ContactInfo : BaseEntity
    {
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string FooterAbout { get; set; } = string.Empty;

        public ICollection<SocialLink> SocialLinks { get; set; } = new List<SocialLink>();
    }
}
