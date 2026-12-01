using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.CommentDTOs
{
    public class ResultCommentDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid NewsId { get; set; }
        public Guid? ParentCommentId { get; set; }
        public List<ResultCommentDto> Replies { get; set; } = new();
        public bool IsFromAdmin { get; set; }
        public bool IsRead { get; set; }
    }
}
