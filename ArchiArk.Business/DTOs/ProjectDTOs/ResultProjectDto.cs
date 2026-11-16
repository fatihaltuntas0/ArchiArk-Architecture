using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.ProjectDTOs
{
    public class ResultProjectDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? WebsiteUrl { get; set; }
        public string ProjectCategoryName { get; set; } = string.Empty;
        public Guid ProjectCategoryId { get; set; }
        public List<Guid> ServiceIds { get; set; } = new();
        public List<string> ServiceTitles { get; set; } = new();
    }
}
