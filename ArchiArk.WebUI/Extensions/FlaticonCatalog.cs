using System.Text.RegularExpressions;

namespace ArchiArk.WebUI.Extensions
{
    // The icons the public site can render: read from the template's flaticon.css, so a new glyph
    // added to the font shows up in the admin picker without any code change.
    public static partial class FlaticonCatalog
    {
        private const string CssPath = "archiark-main/fonts/flaticon/font/flaticon.css";

        // Turkish labels for the known glyphs; unknown ones fall back to a humanized class name
        private static readonly Dictionary<string, string> Labels = new()
        {
            ["flaticon-compass"] = "Pusula",
            ["flaticon-plan"] = "Plan",
            ["flaticon-color-palette"] = "Renk Paleti",
            ["flaticon-ruler"] = "Cetvel",
            ["flaticon-architect"] = "Mimar",
            ["flaticon-wall"] = "Duvar",
        };

        private static List<(string Value, string Label)> _cache;

        public static IReadOnlyList<(string Value, string Label)> GetIcons(IWebHostEnvironment env)
        {
            if (_cache is not null) return _cache;

            var file = env.WebRootFileProvider.GetFileInfo(CssPath);
            if (!file.Exists) return [];

            using var reader = new StreamReader(file.CreateReadStream());
            var css = reader.ReadToEnd();

            _cache = IconClassRegex().Matches(css)
                .Select(m => m.Groups[1].Value)
                .Distinct()
                .Select(name => (name, Labels.TryGetValue(name, out var label) ? label : Humanize(name)))
                .ToList();

            return _cache;
        }

        private static string Humanize(string className)
            => char.ToUpper(className["flaticon-".Length]) + className["flaticon-".Length..][1..].Replace('-', ' ');

        [GeneratedRegex(@"\.(flaticon-[a-z0-9-]+):before")]
        private static partial Regex IconClassRegex();
    }
}
