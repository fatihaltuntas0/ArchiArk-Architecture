namespace ArchiArk.WebUI.DTOs.NewsDTOs
{
    public class ResultNewsDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public Guid CategoryId { get; set; }
        public List<Guid> TagIds { get; set; } = new();
        public string AuthorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<string> TagNames { get; set; } = new();
    }
}
