using Microsoft.AspNetCore.Mvc;
using Web.Api.Core.Dtos;

namespace Web.Api.Extensions;

/// <summary>
/// Maps application <see cref="Result"/> errors to RFC 9457 <see cref="ProblemDetails"/> HTTP responses.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a failed <see cref="Result"/> into an RFC 9457 <see cref="ObjectResult"/>.
    /// </summary>
    public static ActionResult ToProblemResult(this Error error, HttpContext httpContext)
    {
        var (statusCode, title) = error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation Failed"),
            ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Not Found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = error.Description,
            Instance = httpContext.Request.Path,
            Type = $"https://httpstatuses.com/{statusCode}"
        };

        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
}
