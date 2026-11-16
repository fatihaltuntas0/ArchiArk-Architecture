using ArchiArk.Entity.Entities.Common;
using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Entity.Entities
{
    public class AboutUs : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public AboutSection Section { get; set; }
    }
}
