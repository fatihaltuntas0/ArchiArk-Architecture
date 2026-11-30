namespace ArchiArk.WebUI.Options
{
    public class ApiOptions
    {
        public string BaseUrl { get; set; }

        public const int DefaultTimeoutSeconds = 15;
        public const int DefaultUploadTimeoutSeconds = 120;

        // Shared HttpClient timeout for every client except uploads.
        public int TimeoutSeconds { get; set; } = DefaultTimeoutSeconds;

        // Longer timeout for the file/upload client only (admin image uploads to S3 through the API).
        public int UploadTimeoutSeconds { get; set; } = DefaultUploadTimeoutSeconds;
    }
}
