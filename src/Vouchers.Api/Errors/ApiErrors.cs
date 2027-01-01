using Microsoft.AspNetCore.Mvc;

namespace Vouchers.Api.Errors;

/// <summary>Every error response is a ProblemDetails with a stable <c>code</c>.</summary>
public static class ApiErrors
{
    public const string CodeKey = "code";

    public static IServiceCollection AddApiErrors(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            if (!context.ProblemDetails.Extensions.ContainsKey(CodeKey))
                context.ProblemDetails.Extensions[CodeKey] = DefaultCode(context.ProblemDetails);
        });

        // Malformed bodies become a 400 ProblemDetails in every environment instead of an exception.
        services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

        return services;
    }

    public static IResult Problem(int status, string code, string title) =>
        Results.Problem(statusCode: status, title: title,
            extensions: new Dictionary<string, object?> { [CodeKey] = code });

    private static string DefaultCode(ProblemDetails problem) => problem.Status switch
    {
        400 => "request.invalid",
        401 => "auth.unauthorized",
        404 => "resource.not_found",
        405 => "request.method_not_allowed",
        415 => "request.unsupported_media_type",
        429 => "auth.throttled",
        >= 500 => "server.error",
        _ => "request.failed",
    };
}
