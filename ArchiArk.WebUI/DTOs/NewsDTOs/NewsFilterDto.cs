namespace ArchiArk.WebUI.DTOs.NewsDTOs
{
    // Mirrors the API's NewsFilterDto (query string of GET api/News/published)
    public class NewsFilterDto
    {
        public Guid? CategoryId { get; set; }
        public Guid? TagId { get; set; }
        public string Search { get; set; }
        public int? Take { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}
