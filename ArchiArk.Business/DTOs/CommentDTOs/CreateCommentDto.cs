namespace ArchiArk.Business.DTOs.CommentDTOs
{
    public class CreateCommentDto
    {
        // Name and email are NOT part of the body: the API takes them from the logged-in user's token
        public string Message { get; set; } = string.Empty;
        public Guid NewsId { get; set; }
        public Guid? ParentCommentId { get; set; }
    }
}
