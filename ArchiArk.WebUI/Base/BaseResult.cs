using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace ArchiArk.WebUI.Base
{
    public class BaseResult<T>
    {
        public T? Data { get; set; }
        public List<Error>? Errors { get; set; }
        [JsonIgnore] 
        public bool IsFailure => Errors is { Count: > 0 };
        [JsonIgnore] 
        public bool IsSuccessful => !IsFailure;
    }

    public class Error
    {
        public string PropertyName { get; set; }
        public string ErrorMessage { get; set; }    
    }
}
