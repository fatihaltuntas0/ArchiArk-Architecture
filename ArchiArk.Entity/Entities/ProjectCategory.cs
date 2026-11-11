using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.Entity.Entities
{
    public class ProjectCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
