namespace ArchiArk.Business.DTOs.CommentDTOs
{
    public class CreateCommentDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid NewsId { get; set; }
        public Guid? ParentCommentId { get; set; }
        public string? Website { get; set; }
    }
}
