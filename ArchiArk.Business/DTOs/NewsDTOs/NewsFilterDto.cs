namespace ArchiArk.Business.DTOs.NewsDTOs
{
    public class NewsFilterDto
    {
        public Guid? CategoryId { get; set; }
        public Guid? TagId { get; set; }
        public string? Search { get; set; }
        public int? Take { get; set; }
    }
}
