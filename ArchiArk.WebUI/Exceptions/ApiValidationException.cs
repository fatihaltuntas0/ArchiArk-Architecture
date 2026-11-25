using ArchiArk.WebUI.Base;

namespace ArchiArk.WebUI.Exceptions
{
    public class ApiValidationException(List<Error> errors) : Exception("API tarafından validasyon hatası alındı.")
    {
        public List<Error>? Errors { get; } = errors ?? [];
    }
}
