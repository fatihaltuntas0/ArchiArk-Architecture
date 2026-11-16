using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public static class RuleBuilderExtensions
    {
        // Accepts an absolute http(s) URL or a site-relative path such as "/images/a.jpg"
        public static IRuleBuilderOptions<T, string?> MustBeUrlOrPath<T>(this IRuleBuilder<T, string?> ruleBuilder)
        {
            return ruleBuilder
                .Must(value =>
                    value is not null &&
                    (value.StartsWith('/') ||
                     (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                      (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))))
                .WithMessage("Geçerli bir URL veya '/' ile başlayan bir yol girin.");
        }
    }
}
