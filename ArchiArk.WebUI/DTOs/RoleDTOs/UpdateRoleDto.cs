using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.RoleDTOs
{
    public class UpdateRoleDto : IHasId
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
