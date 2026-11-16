namespace ArchiArk.Business.DTOs.NewsDTOs
{
    public class UpdateNewsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public Guid CategoryId { get; set; }
        public List<Guid> TagIds { get; set; } = new();
    }
}
