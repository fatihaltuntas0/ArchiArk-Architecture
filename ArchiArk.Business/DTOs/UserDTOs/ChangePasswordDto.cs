namespace ArchiArk.Business.DTOs.UserDTOs
{
    // The logged-in user changes their own password; the user id comes from the token, never from the body.
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
