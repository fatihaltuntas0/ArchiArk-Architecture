using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.ProjectDTOs;

namespace ArchiArk.WebUI.Models
{
    public class ProjectListViewModel
    {
        public PagedResultDto<ResultProjectDto> Projects { get; set; } = new();
        public Guid? CategoryId { get; set; }
    }
}
