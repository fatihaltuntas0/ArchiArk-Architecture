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
    }
}
