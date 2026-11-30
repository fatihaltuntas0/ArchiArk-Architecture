using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.DTOs.NewsDTOs;

namespace ArchiArk.WebUI.Models
{
    public class NewsListViewModel
    {
        public PagedResultDto<ResultNewsDto> News { get; set; } = new();
        public string Search { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? TagId { get; set; }
        public List<ResultCategoryDto> Categories { get; set; } = new();
    }
}
