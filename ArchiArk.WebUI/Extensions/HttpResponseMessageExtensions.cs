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

            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();

            if (result is null)
                throw new InvalidOperationException($"API geçersiz yanıt döndü ({(int)response.StatusCode}).");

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

            BaseResult<T> result = null;
            try
            {
                result = await response.Content.ReadFromJsonAsync<BaseResult<T>>();
            }
            catch (System.Text.Json.JsonException) { }

            return result ?? throw new InvalidOperationException($"API geçersiz yanıt döndü ({(int)response.StatusCode}).");
        }
    }
}
