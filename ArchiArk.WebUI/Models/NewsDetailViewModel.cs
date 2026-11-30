using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.DTOs.NewsDTOs;

namespace ArchiArk.WebUI.Models
{
    public class NewsDetailViewModel
    {
        public ResultNewsDto News { get; set; }
        public List<ResultPublicCommentDto> Comments { get; set; } = new();
        public List<ResultCategoryDto> Categories { get; set; } = new();
        public CreateCommentDto NewComment { get; set; } = new();
        public Guid? ReplyTo { get; set; }
        public string ReplyToName { get; set; }
    }
}
