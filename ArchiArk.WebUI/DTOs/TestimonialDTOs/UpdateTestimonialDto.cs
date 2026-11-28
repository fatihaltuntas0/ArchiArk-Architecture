using ArchiArk.WebUI.DTOs.Base;
using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.DTOs.TestimonialDTOs
{
    public class UpdateTestimonialDto : IHasId, IImageUpload
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        [JsonIgnore]
        public IFormFile File { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
