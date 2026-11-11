using ArchiArk.Entity.Entities.Common;
using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Entity.Entities
{
    public class SocialLink: BaseEntity
    {
        public SocialPlatform Platform {get; set; }
        public string Url { get; set; } = string.Empty;
        
        public Guid? TeamMemberId { get; set; }
        public TeamMember? TeamMember { get; set; }

        public Guid? ContactInfoId { get; set; }
        public ContactInfo? ContactInfo { get; set; } 
    }
}
