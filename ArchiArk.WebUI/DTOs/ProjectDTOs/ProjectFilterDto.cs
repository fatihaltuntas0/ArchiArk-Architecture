namespace ArchiArk.WebUI.DTOs.ProjectDTOs
{
    // Mirrors the API's ProjectFilterDto (query string of GET api/Projects/filter)
    public class ProjectFilterDto
    {
        public Guid? ProjectCategoryId { get; set; }
        public Guid? ExcludeId { get; set; }
        public Guid? ServiceId { get; set; }
        public int? Take { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}
