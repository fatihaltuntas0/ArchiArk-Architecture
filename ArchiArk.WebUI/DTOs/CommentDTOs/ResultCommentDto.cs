namespace ArchiArk.WebUI.DTOs.CommentDTOs
{
    public class ResultCommentDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid NewsId { get; set; }
        public Guid? ParentCommentId { get; set; }
        public bool IsFromAdmin { get; set; }
        public bool IsRead { get; set; }
        public List<ResultCommentDto> Replies { get; set; } = new();
    }
}
