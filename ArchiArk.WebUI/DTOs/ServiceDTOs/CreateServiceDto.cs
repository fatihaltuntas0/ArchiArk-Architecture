using ArchiArk.WebUI.DTOs.Base;
using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.DTOs.ServiceDTOs
{
    public class CreateServiceDto : IImageUpload
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string ImageUrl { get; set; }
        [JsonIgnore]
        public IFormFile File { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
