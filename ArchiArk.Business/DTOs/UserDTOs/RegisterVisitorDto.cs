namespace ArchiArk.Business.DTOs.UserDTOs
{
    // Public sign-up of a site visitor: no UserName (the email is used) and no role (always "User")
    public class RegisterVisitorDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
