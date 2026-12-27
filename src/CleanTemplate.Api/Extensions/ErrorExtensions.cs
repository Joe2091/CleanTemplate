using CleanTemplate.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace CleanTemplate.Api.Extensions;

public static class ErrorExtensions
{
    /// <summary>Turns an expected error into a problem details response with the matching status code.</summary>
    public static ObjectResult ToProblem(this ControllerBase controller, Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        return controller.Problem(
            detail: error.Description,
            statusCode: statusCode,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }
}
