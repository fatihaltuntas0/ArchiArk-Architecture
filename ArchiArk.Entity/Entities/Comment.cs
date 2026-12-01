using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class Comment : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        
        public Guid NewsId { get; set; }
        public News News { get; set; } = null!;

        public Guid? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
        public string? Website { get; set; }

        // Author account (null for comments written before login was required); no navigation, Identity users are not BaseEntity
        public Guid? UserId { get; set; }
        // True for replies written from the admin panel (shown with a badge on the site)
        public bool IsFromAdmin { get; set; }
        // Unread flag for the admin sidebar counter
        public bool IsRead { get; set; }
    }
}
