// Alquimio Learning Platform - Platform API host (modular monolith, ADR-001).
// Module registration, Problem Details, OpenAPI, health checks and rate limiting arrive in ST-1.09,
// test-first, once the test dependencies are approved (docs/engineering/DEPENDENCIES.md).
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Run();

/// <summary>Entry point marker, exposed for integration tests (WebApplicationFactory).</summary>
public partial class Program;
