using Microsoft.Extensions.DependencyInjection;

namespace Shared.Errors;

public static class ErrorHandlingExtension
{
    public static IServiceCollection AddSharedErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
            options.CustomizeProblemDetails = ctx =>
                ctx.ProblemDetails.Extensions["correlationId"] = ctx.HttpContext.TraceIdentifier);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }
}