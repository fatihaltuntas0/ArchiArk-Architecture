using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.ProjectCategoryDTOs
{
    public class UpdateProjectCategoryDto : IHasId
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
