using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.Exceptions;

namespace ArchiArk.WebUI.Extensions
{
    public static class HttpResponseMessageExtensions
    {
        public static async Task<BaseResult<object>> ReadResultAsync(this HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                throw new ApiValidationException([new Error { ErrorMessage = "Bu işlem için yetkiniz yok." }]);

            // The API rejected the token (empty body). TokenHandler has already ended the session and set the login redirect,
            // so this must not be read as JSON (that used to surface as a 503 "service unavailable" page).
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new ApiValidationException([new Error { ErrorMessage = "Oturumunuz sona erdi. Lütfen yeniden giriş yapın." }]);

            ThrowIfServerError(response);

            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();

            if (result is null)
                throw new ApiUnavailableException($"API geçersiz yanıt döndü ({(int)response.StatusCode}).");

            if (result.IsFailure)
                throw new ApiValidationException(result.Errors);

            return result;
        }

        // Get/Delete: the error body is also a BaseResult, so it does not throw; it only catches a null/invalid response.
        public static async Task<BaseResult<T>> ReadBodyAsync<T>(this HttpResponseMessage response)
        {
            // A missing permission comes back as an empty 403: turn it into a failure result so a page that also
            // reads another module's data (dashboard, comment list) shows what it can instead of a 500.
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                return new BaseResult<T>
                {
                    Errors = [new Error { ErrorMessage = "Bu işlem için yetkiniz yok." }]
                };
            }

            ThrowIfServerError(response);

            BaseResult<T> result = null;
            try
            {
                result = await response.Content.ReadFromJsonAsync<BaseResult<T>>();
            }
            catch (System.Text.Json.JsonException) { }

            return result ?? throw new ApiUnavailableException($"API geçersiz yanıt döndü ({(int)response.StatusCode}).");
        }

        // A 5xx means the API itself is broken or down; 4xx (401/403/404, failure bodies) are handled by the callers.
        private static void ThrowIfServerError(HttpResponseMessage response)
        {
            if ((int)response.StatusCode >= 500)
                throw new ApiUnavailableException($"API şu anda kullanılamıyor ({(int)response.StatusCode}).");
        }
    }
}
