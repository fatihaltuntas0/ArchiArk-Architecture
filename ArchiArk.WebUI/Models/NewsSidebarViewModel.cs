using ArchiArk.WebUI.DTOs.CategoryDTOs;

namespace ArchiArk.WebUI.Models
{
    public class NewsSidebarViewModel
    {
        public List<ResultCategoryDto> Categories { get; set; } = new();
        public string Search { get; set; }
    }
}
