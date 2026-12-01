namespace ArchiArk.WebUI.DTOs.UserDTOs
{
    // Mirrors the API's ChangePasswordDto
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
