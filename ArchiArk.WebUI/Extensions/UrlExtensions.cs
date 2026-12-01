namespace ArchiArk.WebUI.Extensions
{
    public static class UrlExtensions
    {
        // True for an absolute http(s) URL only (the only kind rendered as an external link)
        public static bool IsHttpUrl(this string url)
            => Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

        // An empty image address becomes the given template image instead of a broken <img>
        public static string OrFallback(this string url, string fallback)
            => string.IsNullOrWhiteSpace(url) ? fallback : url;
    }
}
