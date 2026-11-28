using System.Diagnostics;
using Alquimio.Api.Resources;
using Microsoft.Extensions.Localization;

namespace Alquimio.Api.Hosting;

/// <summary>RFC 9457 Problem Details with stable <c>type</c> URIs and localized title/detail (doc 16 §2-3).</summary>
internal static class ProblemDetailsSetup
{
    public const string TypeBaseUri = "https://alquimio.net/problems/";

    /// <summary>Code used for any error status without a catalog entry.</summary>
    public const string FallbackCode = "error";

    // Generic codes for statuses the host or framework produce without a specific type (doc 16 §3 + A-23).
    // Endpoint-specific codes (e.g. consent-required) set their own type and are left untouched.
    private static readonly Dictionary<int, string> CodesByStatus = new()
    {
        [StatusCodes.Status400BadRequest] = "validation-failed",
        [StatusCodes.Status401Unauthorized] = "unauthenticated",
        [StatusCodes.Status403Forbidden] = "forbidden",
        [StatusCodes.Status404NotFound] = "not-found",
        [StatusCodes.Status405MethodNotAllowed] = "method-not-allowed",
        [StatusCodes.Status409Conflict] = "conflict",
        [StatusCodes.Status412PreconditionFailed] = "precondition-failed",
        [StatusCodes.Status415UnsupportedMediaType] = "unsupported-media-type",
        [StatusCodes.Status428PreconditionRequired] = "precondition-required",
        [StatusCodes.Status429TooManyRequests] = "rate-limited",
        [StatusCodes.Status500InternalServerError] = "internal-error",
    };

    public static IServiceCollection AddApiProblemDetails(this IServiceCollection services) =>
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var problem = context.ProblemDetails;
            var status = problem.Status ?? context.HttpContext.Response.StatusCode;

            // Exception data never leaves the API (it may hold secrets or PII, ADR-019).
            problem.Extensions.Remove("exception");

            if (IsFrameworkDefaultType(problem.Type))
            {
                var code = CodesByStatus.GetValueOrDefault(status, FallbackCode);
                var messages = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<ProblemMessages>>();
                problem.Type = TypeBaseUri + code;
                problem.Title = messages[$"{code}.title"];
                // Keep a detail the endpoint wrote on purpose, except on 500 where it could be an exception message.
                if (problem.Detail is null || status >= StatusCodes.Status500InternalServerError)
                {
                    problem.Detail = messages[$"{code}.detail"];
                }
            }

            problem.Extensions["traceId"] = Activity.Current?.TraceId.ToString() ?? context.HttpContext.TraceIdentifier;
        });

    // ASP.NET Core fills an RFC 9110 link when nobody set a type.
    private static bool IsFrameworkDefaultType(string? type) =>
        type is null || type.StartsWith("https://tools.ietf.org/", StringComparison.Ordinal)
                     || type.StartsWith("https://datatracker.ietf.org/", StringComparison.Ordinal);
}
