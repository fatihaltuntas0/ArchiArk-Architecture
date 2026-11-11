using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class Testimonial : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
    }
}
