using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace ArchiArk.Business.Base
{
    public class BaseResult<T>
    {
        public T? Data { get; set; }
        public IEnumerable<object>? Errors { get; set; }
        [JsonIgnore]
        public ErrorType ErrorType { get; set; }
        [JsonIgnore]
        public bool IsSuccessful => Errors == null || !Errors.Any();
        [JsonIgnore]
        public bool IsFailure => !IsSuccessful;


        public static BaseResult<T> Success(T? data)
        {
            return new BaseResult<T> { Data = data };
        }

        public static BaseResult<T> Success()
        {
            return new BaseResult<T> { Errors = null };
        }

        public static BaseResult<T> Fail(string errorMessage, ErrorType errorType = ErrorType.Validation) => CreateFailure([new { ErrorMessage = errorMessage }], errorType);

        public static BaseResult<T> Fail(IEnumerable<ValidationFailure> failures, ErrorType errorType = ErrorType.Validation) => CreateFailure(failures.Select(f => new { f.PropertyName, f.ErrorMessage }), errorType);

        public static BaseResult<T> Fail(IEnumerable<IdentityError> failures, ErrorType errorType = ErrorType.Validation) => CreateFailure(failures.Select(f => new { f.Code, f.Description }), errorType);

        private static BaseResult<T> CreateFailure(IEnumerable<object> errors, ErrorType errorType) => new() { Errors = errors, ErrorType = errorType };
    }
}
