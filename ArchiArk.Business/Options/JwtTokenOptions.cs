namespace ArchiArk.Business.Options
{
    public class JwtTokenOptions
    {
        public string Issuer { get; set; }   // For example: https://api.archiark.com 
        public string Audience { get; set; } // For example: https://www.archiark.com
        public string Key { get; set; }
        public int ExpireInMinutes { get; set; }
    }
}
