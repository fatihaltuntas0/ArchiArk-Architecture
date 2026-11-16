using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.CommentDTOs
{
    public class ResultPublicCommentDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? ParentCommentId { get; set; }
        public List<ResultPublicCommentDto> Replies { get; set; } = new();
    }
}
