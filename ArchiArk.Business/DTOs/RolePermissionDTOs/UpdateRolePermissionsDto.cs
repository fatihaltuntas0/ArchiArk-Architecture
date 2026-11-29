namespace ArchiArk.Business.DTOs.RolePermissionDTOs
{
    public class UpdateRolePermissionsDto
    {
        public Guid RoleId { get; set; }
        public List<string> Permissions { get; set; } = [];
    }
}
