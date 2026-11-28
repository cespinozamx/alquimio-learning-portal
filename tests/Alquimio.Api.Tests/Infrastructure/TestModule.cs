using Alquimio.BuildingBlocks.Web.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.Api.Tests.Infrastructure;

/// <summary>Test-only module: real endpoints to drive the host pipeline (never registered in production).</summary>
public sealed class TestModule : IModule
{
    public const string SecretDetail = "connection string Password=hunter2";

    public string Name => "test";

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/ping", () => Results.Ok());
        endpoints.MapGet("/boom", string () => throw new InvalidOperationException(SecretDetail));
        endpoints.MapGet("/conflict", () => Results.Problem(detail: CustomDetail, statusCode: StatusCodes.Status409Conflict));
        endpoints.MapGet("/consent", () => Results.Problem(
            type: CustomType, title: CustomTitle, detail: CustomDetail, statusCode: StatusCodes.Status403Forbidden));
    }

    public const string CustomDetail = "Endpoint-specific detail.";
    public const string CustomTitle = "Endpoint-specific title.";
    public const string CustomType = "https://alquimio.net/problems/consent-required";
}
