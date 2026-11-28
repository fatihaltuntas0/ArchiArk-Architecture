using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.Exceptions;

namespace ArchiArk.WebUI.Extensions
{
    public static class HttpResponseMessageExtensions
    {
        public static async Task<BaseResult<object>> ReadResultAsync(this HttpResponseMessage response)
        {
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();

            if (result is null)
                throw new InvalidOperationException($"API geçersiz yanıt döndü ({(int)response.StatusCode}).");

            if (result.IsFailure)
                throw new ApiValidationException(result.Errors);

            return result;
        }

        // Get/Delete: hata gövdesi de BaseResult olduğundan fırlatmaz, sadece null/geçersiz yanıtı yakalar.
        public static async Task<BaseResult<T>> ReadBodyAsync<T>(this HttpResponseMessage response)
        {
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
