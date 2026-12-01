namespace ArchiArk.Business.DTOs.CommentDTOs
{
    // Reply written from the admin panel; the news and the author come from the parent comment and the token
    public class CreateAdminReplyDto
    {
        public Guid ParentCommentId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
