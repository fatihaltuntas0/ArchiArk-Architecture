using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class Project : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? WebsiteUrl { get; set; }

        public Guid ProjectCategoryId { get; set; }
        public ProjectCategory ProjectCategory { get; set; } = null!;
        public ICollection<Service> Services { get; set; } = new List<Service>();
    }
}
