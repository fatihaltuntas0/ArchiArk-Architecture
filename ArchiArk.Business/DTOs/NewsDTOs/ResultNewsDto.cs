using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.NewsDTOs
{
    public class ResultNewsDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public List<Guid> TagIds { get; set; } = new();
        public List<string> TagNames { get; set; } = new();
    }
}
