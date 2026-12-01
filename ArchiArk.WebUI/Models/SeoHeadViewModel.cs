namespace ArchiArk.WebUI.Models
{
    // Everything the public <head> needs; built by _UILayoutHeadViewComponent from ViewData and the site info
    public class SeoHeadViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string CanonicalUrl { get; set; }
        public string ImageUrl { get; set; }
    }
}
