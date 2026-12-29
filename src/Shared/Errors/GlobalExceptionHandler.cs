using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shared.Errors;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, code, title) = exception switch
        {
            AppException app => (app.StatusCode, app.Code, app.Message),
            _ => (StatusCodes.Status500InternalServerError, "internal_error", "An unexpected error occured")
        };
        
        if(status >= 500)
            logger.LogError(exception, "Unhandled exception, Trace {TraceId}", httpContext.TraceIdentifier);
        else
            logger.LogWarning("Handle {Code} ({Status}). Trace {TraceId}", code, status, httpContext.TraceIdentifier);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = exception.GetType().FullName,
            Instance = httpContext.Request.Path
        };

        problem.Extensions["code"] = code;

        if (exception is ValidationException validation)
            problem.Extensions["errors"] = validation.Errors;
        if (status >= 500 && environment.IsDevelopment())
            problem.Detail = exception.ToString();

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}