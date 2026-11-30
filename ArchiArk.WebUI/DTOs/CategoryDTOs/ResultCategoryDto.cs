namespace ArchiArk.WebUI.DTOs.CategoryDTOs
{
    public class ResultCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int PublishedNewsCount { get; set; }
    }
}
