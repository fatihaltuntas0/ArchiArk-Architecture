namespace ArchiArk.WebUI.DTOs.CommentDTOs
{
    // Mirrors the API's ResultPublicCommentDto (public read, no Email)
    public class ResultPublicCommentDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid? ParentCommentId { get; set; }
        public bool IsFromAdmin { get; set; }
        public List<ResultPublicCommentDto> Replies { get; set; } = new();
    }
}
