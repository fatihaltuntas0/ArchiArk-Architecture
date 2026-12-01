using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.CommentDTOs
{
    public class ResultPublicCommentDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid? ParentCommentId { get; set; }
        public bool IsFromAdmin { get; set; }
        public List<ResultPublicCommentDto> Replies { get; set; } = new();
    }
}
