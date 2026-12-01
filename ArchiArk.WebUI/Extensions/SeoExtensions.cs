using System.Net;
using System.Text.RegularExpressions;

namespace ArchiArk.WebUI.Extensions
{
    public static partial class SeoExtensions
    {
        // Search engines show about 150-160 characters
        private const int MaxDescriptionLength = 160;

        // Turns admin text (may contain HTML from the rich text editor) into one plain, trimmed line for <meta name="description">
        public static string ToMetaDescription(this string text, int max = MaxDescriptionLength)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var plain = WebUtility.HtmlDecode(HtmlTags().Replace(text, " "));
            plain = Whitespace().Replace(plain, " ").Trim();
            if (plain.Length <= max) return plain;

            // Cut at a word boundary
            var cut = plain[..max];
            var lastSpace = cut.LastIndexOf(' ');
            if (lastSpace > max / 2) cut = cut[..lastSpace];
            return cut.TrimEnd(' ', ',', '.', ';', ':') + "…";
        }

        // An address from the admin ("/uploads/x.jpg" or a full URL) as an absolute URL (Open Graph images must be absolute)
        public static string ToAbsoluteUrl(this string url, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;
            if (Uri.TryCreate(url, UriKind.Absolute, out var absolute)) return absolute.AbsoluteUri;
            return baseUrl.TrimEnd('/') + "/" + url.TrimStart('/');
        }

        [GeneratedRegex("<[^>]+>")]
        private static partial Regex HtmlTags();

        [GeneratedRegex(@"\s+")]
        private static partial Regex Whitespace();
    }
}
