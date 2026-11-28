using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.BuildingBlocks.Web.Modules;

public static partial class ModuleExtensions
{
    [GeneratedRegex("^[a-z][a-z0-9]*(-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex KebabCase();

    public const string ApiPrefix = "/api/v1";

    /// <summary>Registers each module's services and the module itself (explicit list, no assembly scanning).</summary>
    public static IServiceCollection AddModules(
        this IServiceCollection services, IConfiguration configuration, params IModule[] modules)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(modules);

        foreach (var module in modules)
        {
            module.AddServices(services, configuration);
            services.AddSingleton(module);
        }

        return services;
    }

    /// <summary>Maps every registered module under <c>/api/v1/{module}</c>, tagged with the module name.</summary>
    public static IEndpointRouteBuilder MapModules(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var modules = endpoints.ServiceProvider.GetServices<IModule>().ToList();
        var invalid = modules.FirstOrDefault(m => !KebabCase().IsMatch(m.Name));
        if (invalid is not null)
        {
            throw new InvalidOperationException($"Module name '{invalid.Name}' must be a kebab-case route segment, e.g. 'learning-paths'.");
        }

        var duplicate = modules.GroupBy(m => m.Name, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException($"Module name '{duplicate.Key}' is registered more than once.");
        }

        var api = endpoints.MapGroup(ApiPrefix);
        foreach (var module in modules)
        {
            module.MapEndpoints(api.MapGroup($"/{module.Name}").WithTags(module.Name));
        }

        return endpoints;
    }
}
