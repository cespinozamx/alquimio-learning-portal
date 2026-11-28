// Alquimio Learning Platform - Platform API host (modular monolith, ADR-001; pipeline ST-1.09).
using Alquimio.Api.Hosting;
using Alquimio.BuildingBlocks.Web.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiForwardedHeaders(builder.Configuration);
builder.Services.AddApiLocalization();
builder.Services.AddApiProblemDetails();
builder.Services.AddApiRateLimiting(builder.Configuration);
builder.Services.AddApiOpenApi();
builder.Services.AddApiHealthChecks();
// Modules are added explicitly as they arrive (ST-1.11+), e.g. new IamModule().
builder.Services.AddModules(builder.Configuration);

var app = builder.Build();

// Real client IP first (trusted proxies only), then culture, so every problem response is localized.
app.UseForwardedHeaders();
app.UseRequestLocalization();
app.UseExceptionHandler();
app.UseStatusCodePages();
// ST-1.16: UseAuthentication() goes HERE, before the rate limiter, or the per-user partition never applies.
app.UseRateLimiter();

app.MapApiOpenApi();
app.MapApiHealthChecks();
app.MapModules();

app.Run();

/// <summary>Entry point marker, exposed for integration tests (WebApplicationFactory).</summary>
public partial class Program;
