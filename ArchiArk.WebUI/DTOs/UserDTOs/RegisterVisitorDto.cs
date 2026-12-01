namespace ArchiArk.WebUI.DTOs.UserDTOs
{
    // Mirrors the API's RegisterVisitorDto (public sign-up)
    public class RegisterVisitorDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
