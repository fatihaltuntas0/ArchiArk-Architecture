using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.Enums;
using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.DTOs.BannerDTOs
{
    public class UpdateBannerDto : IHasId, IImageUpload
    {
        public Guid Id { get; set; }
        public BannerPage Page { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        [JsonIgnore]
        public IFormFile File { get; set; }
        public string VideoUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
