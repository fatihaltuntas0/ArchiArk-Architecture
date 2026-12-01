namespace ArchiArk.Business.Options
{
    // Optional read-only demo account (section "SeedDemo"): lets reviewers look around the admin panel safely.
    public class SeedDemoOptions
    {
        public string FirstName { get; set; } = "Demo";
        public string LastName { get; set; } = "Kullanıcı";
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
