namespace ArchiArk.Business.DTOs.CommentDTOs
{
    public class UpdateCommentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Website { get; set; }
    }
}
