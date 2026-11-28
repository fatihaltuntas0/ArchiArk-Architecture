using ArchiArk.WebUI.DTOs.Base;
using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.DTOs.NewsDTOs
{
    public class UpdateNewsDto : IHasId, IImageUpload
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        [JsonIgnore]
        public IFormFile File { get; set; }
        public DateTime PublishDate { get; set; } = DateTime.Now;
        public Guid CategoryId { get; set; }
        public List<Guid> TagIds { get; set; } = new();
    }
}
