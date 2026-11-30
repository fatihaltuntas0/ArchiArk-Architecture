namespace ArchiArk.Business.DTOs.RolePermissionDTOs
{
    public class RolePermissionsDto
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        // The Admin role always passes every check, so its permissions are not editable.
        public bool IsAdmin { get; set; }
        // Admin and User permissions are fixed (Admin: everything, User: nothing), so the matrix is read-only.
        public bool IsLocked { get; set; }
        public List<string> Permissions { get; set; } = [];
    }
}
