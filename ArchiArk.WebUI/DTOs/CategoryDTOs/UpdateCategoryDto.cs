using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.CategoryDTOs
{
    public class UpdateCategoryDto : IHasId
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
