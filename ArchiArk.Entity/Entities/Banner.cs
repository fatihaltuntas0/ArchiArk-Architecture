using ArchiArk.Entity.Entities.Common;
using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Entity.Entities
{
    public class Banner : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? VideoUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public BannerPage Page { get; set; }
    }
}
