namespace ArchiArk.Business.DTOs.UserDTOs
{
    public class ResultUserDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? ImageUrl { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }

        public IList<string> Roles { get; set; }
    }
}
