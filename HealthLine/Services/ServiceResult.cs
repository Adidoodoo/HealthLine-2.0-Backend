using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Services
{
    public enum ServiceErrorType
    {
        None,
        Validation,
        Unauthorized,
        Forbidden,
        NotFound,
        Conflict
    }

    public class ServiceResult<T>
    {
        public bool Success { get; private init; }
        public T? Data { get; private init; }
        public string? Message { get; private init; }
        public ServiceErrorType ErrorType { get; private init; }

        public static ServiceResult<T> Ok(T data) =>
            new() { Success = true, Data = data };

        public static ServiceResult<T> Fail(ServiceErrorType errorType, string message) =>
            new() { Success = false, ErrorType = errorType, Message = message };
    }

    public static class ServiceResultExtensions
    {
        public static ObjectResult ToProblem<T>(this ControllerBase controller, ServiceResult<T> result)
        {
            var statusCode = result.ErrorType switch
            {
                ServiceErrorType.Validation => StatusCodes.Status400BadRequest,
                ServiceErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ServiceErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ServiceErrorType.NotFound => StatusCodes.Status404NotFound,
                ServiceErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            return controller.Problem(detail: result.Message, statusCode: statusCode);
        }
    }
}
