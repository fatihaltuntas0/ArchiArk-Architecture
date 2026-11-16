using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public static class RuleBuilderExtensions
    {
        // Accepts an absolute http(s) URL or a site-relative path such as "/images/a.jpg"
        public static IRuleBuilderOptions<T, string?> MustBeUrlOrPath<T>(this IRuleBuilder<T, string?> ruleBuilder)
        {
            return ruleBuilder
                .Must(value => value is not null && (value.StartsWith('/') || IsAbsoluteHttpUrl(value)))
                .WithMessage("Geçerli bir URL veya '/' ile başlayan bir yol girin.");
        }

        // Accepts only an absolute http(s) URL (e.g. social media profile links)
        public static IRuleBuilderOptions<T, string?> MustBeAbsoluteUrl<T>(this IRuleBuilder<T, string?> ruleBuilder)
        {
            return ruleBuilder
                .Must(value => value is not null && IsAbsoluteHttpUrl(value))
                .WithMessage("Geçerli bir URL girin (http:// veya https:// ile başlamalıdır).");
        }

        private static bool IsAbsoluteHttpUrl(string value) =>
            Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
