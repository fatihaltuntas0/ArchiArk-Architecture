namespace ArchiArk.WebUI.DTOs.CommentDTOs
{
    public class CreateCommentDto
    {
        // Name and email come from the API's token, not from the form
        public string Message { get; set; } = string.Empty;
        public Guid NewsId { get; set; }
        public Guid? ParentCommentId { get; set; }
    }
}
