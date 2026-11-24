namespace ArchiArk.Business.DTOs.CategoryDTOs
{
    public class UpdateCategoryDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; } = string.Empty;
    }
}
