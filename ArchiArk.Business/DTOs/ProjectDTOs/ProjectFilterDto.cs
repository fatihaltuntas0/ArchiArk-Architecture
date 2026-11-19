namespace ArchiArk.Business.DTOs.ProjectDTOs
{
    public class ProjectFilterDto
    {
        public Guid? ProjectCategoryId { get; set; }
        public Guid? ExcludeId { get; set; }
        public int? Take { get; set; }
    }
}
