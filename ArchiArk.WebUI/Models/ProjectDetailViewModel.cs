using ArchiArk.WebUI.DTOs.ProjectDTOs;

namespace ArchiArk.WebUI.Models
{
    public class ProjectDetailViewModel
    {
        public ResultProjectDto Project { get; set; }
        public List<ResultProjectDto> Related { get; set; } = new();
    }
}
