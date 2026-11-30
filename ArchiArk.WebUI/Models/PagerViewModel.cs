namespace ArchiArk.WebUI.Models
{
    public class PagerViewModel
    {
        public int Page { get; set; }
        public int TotalPages { get; set; }
        // Absolute path of the list page, e.g. "/haberler"
        public string BasePath { get; set; }
        // Extra query values to keep on every link (empty values are skipped); "sayfa" is added by the pager
        public Dictionary<string, string> Query { get; set; } = new();

        // Single source of the list link format: empty query values are skipped, "sayfa" is omitted for page 1
        public static string BuildUrl(string basePath, Dictionary<string, string> query, int page)
        {
            var parts = query
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}")
                .ToList();
            if (page > 1) parts.Add($"sayfa={page}");
            return parts.Count > 0 ? basePath + "?" + string.Join("&", parts) : basePath;
        }
    }
}
