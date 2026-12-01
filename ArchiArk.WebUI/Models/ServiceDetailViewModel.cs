using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.DTOs.ServiceDTOs;

namespace ArchiArk.WebUI.Models
{
    public class ServiceDetailViewModel
    {
        public ResultServiceDto Service { get; set; }
        public List<ResultProjectDto> Projects { get; set; } = new();
    }
}
