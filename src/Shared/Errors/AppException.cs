using Microsoft.AspNetCore.Http;

namespace Shared.Errors;

public abstract class AppException(string code, string message, int statusCode) : Exception(message)
{
    public string Code { get; } = code;
    public int StatusCode { get; } = statusCode;
}

public sealed class NotFoundException(string code, string message) : AppException(code, message, StatusCodes.Status404NotFound);
public sealed class ConflictException(string code, string message) : AppException(code, message, StatusCodes.Status409Conflict);
public sealed class ForbiddenException(string code, string message) : AppException(code, message, StatusCodes.Status403Forbidden);

public sealed class ValidationException(IDictionary<string, string[]> errors) : AppException("validation_failed",
    "One or more validation errors occurred", StatusCodes.Status400BadRequest)
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}