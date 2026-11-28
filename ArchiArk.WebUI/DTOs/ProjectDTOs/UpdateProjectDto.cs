using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.DTOs.ProjectDTOs
{
    public class UpdateProjectDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        [JsonIgnore]
        public IFormFile? File { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string WebsiteUrl { get; set; }
        public Guid ProjectCategoryId { get; set; }
        public List<Guid> ServiceIds { get; set; } = new();
    }
}
