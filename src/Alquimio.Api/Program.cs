// Alquimio Learning Platform - Platform API host (modular monolith, ADR-001; pipeline ST-1.09).
using Alquimio.Api.Hosting;
using Alquimio.BuildingBlocks.Identifiers;
using Alquimio.BuildingBlocks.Web.Modules;
using Alquimio.Modules.Iam.Endpoints;
using Alquimio.Modules.Platform.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiForwardedHeaders(builder.Configuration);
builder.Services.AddApiLocalization();
builder.Services.AddApiProblemDetails();
builder.Services.AddApiRateLimiting(builder.Configuration);
builder.Services.AddApiOpenApi();
builder.Services.AddApiHealthChecks();
// Keys sorted the way SQL Server sorts uniqueidentifier (D-20); time from TimeProvider so tests control the clock.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IIdGenerator, SqlServerOrderedIdGenerator>();
// Modules are listed explicitly (no assembly scanning); each brings its DbContext and SQL readiness check (ST-1.11).
builder.Services.AddModules(builder.Configuration, new IamModule(), new PlatformModule());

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
