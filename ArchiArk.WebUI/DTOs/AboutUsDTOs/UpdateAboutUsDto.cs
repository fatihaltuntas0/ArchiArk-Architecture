using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.Enums;
using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.DTOs.AboutUsDTOs
{
    public class UpdateAboutUsDto : IHasId, IImageUpload
    {
        public Guid Id { get; set; }
        public AboutSection Section { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        [JsonIgnore]
        public IFormFile File { get; set; }
    }
}
