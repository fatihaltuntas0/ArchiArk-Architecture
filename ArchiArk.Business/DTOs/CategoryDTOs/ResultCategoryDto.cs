using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.CategoryDTOs
{
    public class ResultCategoryDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public int PublishedNewsCount { get; set; }
    }
}
