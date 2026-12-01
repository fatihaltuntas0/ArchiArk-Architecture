namespace ArchiArk.WebUI.DTOs.CommentDTOs
{
    // Admin reply form. ParentName/ParentMessage are display-only (posted back so a failed submit can show them again).
    public class ReplyCommentDto
    {
        public Guid ParentCommentId { get; set; }
        public string Message { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonIgnore]
        public string ParentName { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string ParentMessage { get; set; }
    }
}
