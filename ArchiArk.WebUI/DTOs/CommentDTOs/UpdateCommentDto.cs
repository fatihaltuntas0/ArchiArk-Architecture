using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.CommentDTOs
{
    public class UpdateCommentDto : IHasId
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Website { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
