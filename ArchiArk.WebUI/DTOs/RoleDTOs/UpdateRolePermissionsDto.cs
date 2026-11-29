namespace ArchiArk.WebUI.DTOs.RoleDTOs
{
    public class UpdateRolePermissionsDto
    {
        public Guid RoleId { get; set; }
        public List<string> Permissions { get; set; } = new();
    }
}
