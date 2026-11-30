namespace ArchiArk.WebUI.Options
{
    public class ApiOptions
    {
        public string BaseUrl { get; set; }

        // Shared HttpClient timeout. Admin image uploads also go through the API, so raise it if large uploads time out.
        public int TimeoutSeconds { get; set; } = 15;
    }
}
