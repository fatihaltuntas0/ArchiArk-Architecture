namespace ArchiArk.WebUI.DTOs.RoleDTOs
{
    public class RolePermissionsDto
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public List<string> Permissions { get; set; } = new();
    }
}
