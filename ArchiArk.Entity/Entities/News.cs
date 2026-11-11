using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class News : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }

        // TEMP: replaced by a User relation once Identity is added.
        public string AuthorName { get; set; } = "Admin";

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
