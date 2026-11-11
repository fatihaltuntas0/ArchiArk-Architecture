using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class Service : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Icon { get; set; } = string.Empty; // etc. "flaticon-compass"
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
