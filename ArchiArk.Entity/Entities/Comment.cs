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
    }
}
