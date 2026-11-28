using ArchUnitNET.Domain;

namespace Alquimio.ArchitectureTests.Rules;

/// <summary>
/// Dependency rules for the modular monolith (ADR-001, CLAUDE.md rule 2, NFR-MNT-02, A-30). Modules live in namespaces
/// and assemblies <c>Alquimio.Modules.{Module}.{Layer}</c>. Each rule returns the offending "source -> target" pairs
/// (or type names); an empty list means the rule holds.
/// </summary>
internal static class DependencyRules
{
    private const string ModulesRoot = "Alquimio.Modules";
    private const string BuildingBlocks = "Alquimio.BuildingBlocks";
    private const string BuildingBlocksWeb = "Alquimio.BuildingBlocks.Web";
    private const string BuildingBlocksPersistence = "Alquimio.BuildingBlocks.Persistence";
    private const string EntityFrameworkCore = "Microsoft.EntityFrameworkCore";
    private static readonly string[] Hosts = ["Alquimio.Api", "Alquimio.Worker"];

    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Endpoints", "Contracts"];
    private static readonly string[] Frameworks = ["Microsoft.AspNetCore", EntityFrameworkCore, "Azure"];

    // Parts of the BCL that mean I/O or data access: they belong in Infrastructure, not in Domain/Application/Contracts.
    private static readonly string[] BclIo = ["System.Data", "System.Net.Http", "System.Net.Sockets"];

    // D-24: the Application layer may log through the abstractions (opaque IDs only, ADR-019). Domain may not.
    private const string ApplicationLogging = "Microsoft.Extensions.Logging";

    // Attributes the compiler embeds in every assembly.
    private static readonly string[] CompilerEmbedded = ["Microsoft.CodeAnalysis", "System.Runtime.CompilerServices"];

    /// <summary>A module may use another module only through its Contracts, and never a host (API, worker).</summary>
    public static IReadOnlyList<string> ModuleBoundaryViolations(Architecture architecture) =>
        Find(architecture, (source, target) =>
            Module(source) is { } from
            && (IsHost(target) || (Module(target) is { } to && from.Name != to.Name && to.Layer != "Contracts")));

    /// <summary>
    /// Allowlists for the inner layers (Domain, Application, Contracts); Infrastructure must not use its Endpoints.
    /// Endpoints may wire Infrastructure (they host the module's composition root).
    /// </summary>
    public static IReadOnlyList<string> LayerViolations(Architecture architecture) =>
        Find(architecture, (source, target) => Module(source) is { } from && from.Layer switch
        {
            "Domain" => !IsAllowedForInnerLayer(from, target, ["Domain", "Contracts"]),
            "Application" => !IsIn(target, ApplicationLogging)
                             && !IsAllowedForInnerLayer(from, target, ["Domain", "Application", "Contracts"]),
            "Contracts" => !IsAllowedForInnerLayer(from, target, ["Contracts"]),
            "Infrastructure" => Module(target) is { } to && to.Name == from.Name && to.Layer == "Endpoints",
            _ => false,
        });

    /// <summary>Every module type sits in a layer namespace, and module assemblies only use their own namespace.</summary>
    public static IReadOnlyList<string> LayerNamespaceViolations(Architecture architecture) =>
        architecture.Types
            .Where(type => !IsCompilerGenerated(type))
            .Where(type => (IsIn(type.Namespace.FullName, ModulesRoot) && Module(type.Namespace.FullName)?.Layer is not { } layer
                            || (Module(type.Namespace.FullName)?.Layer is { } known && !Layers.Contains(known)))
                           || !IsNamespaceAllowedForAssembly(AssemblyName(type), type.Namespace.FullName))
            .Select(type => type.FullName)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

    /// <summary>Module assemblies (<c>Alquimio.Modules.*</c>) may only declare types inside their own namespace.</summary>
    public static bool IsNamespaceAllowedForAssembly(string assemblyName, string ns) =>
        !assemblyName.StartsWith(ModulesRoot + ".", StringComparison.Ordinal) || IsIn(ns, assemblyName);

    /// <summary>
    /// BuildingBlocks never depend on modules or the host. The framework-free part has no framework, the persistence
    /// part uses EF Core only, and the web part may use ASP.NET Core.
    /// </summary>
    public static IReadOnlyList<string> BuildingBlocksViolations(Architecture architecture) =>
        Find(architecture, (source, target) =>
            IsIn(source, BuildingBlocks) && (IsIn(target, ModulesRoot) || IsHost(target)
                                             || IsFrameworkForbidden(source, target)));

    private static bool IsFrameworkForbidden(string source, string target) =>
        !IsIn(source, BuildingBlocksWeb)
        && IsFramework(target)
        && !(IsIn(source, BuildingBlocksPersistence) && IsIn(target, EntityFrameworkCore));

    private static bool IsAllowedForInnerLayer((string Name, string? Layer) from, string target, string[] ownLayers)
    {
        if (target.Length == 0 || CompilerEmbedded.Any(ns => IsIn(target, ns)))
        {
            return true;
        }

        if (IsIn(target, "System"))
        {
            return !BclIo.Any(ns => IsIn(target, ns));
        }

        if (IsIn(target, BuildingBlocks))
        {
            // Only the framework-free part: Web and Persistence belong to Endpoints and Infrastructure.
            return !IsIn(target, BuildingBlocksWeb) && !IsIn(target, BuildingBlocksPersistence);
        }

        return Module(target) is { } to
               && (to.Name == from.Name ? ownLayers.Contains(to.Layer) : to.Layer == "Contracts");
    }

    private static List<string> Find(Architecture architecture, Func<string, string, bool> isViolation) =>
        architecture.Types
            .SelectMany(type => type.Dependencies
                .Where(dependency => isViolation(type.Namespace.FullName, dependency.Target.Namespace.FullName))
                .Select(dependency => $"{type.FullName} -> {dependency.Target.FullName}"))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

    private static (string Name, string? Layer)? Module(string ns)
    {
        if (!IsIn(ns, ModulesRoot) || ns.Length == ModulesRoot.Length)
        {
            return null;
        }

        var segments = ns[(ModulesRoot.Length + 1)..].Split('.');
        return (segments[0], segments.Length > 1 ? segments[1] : null);
    }

    private static bool IsCompilerGenerated(IType type) =>
        type.Name.StartsWith('<') || CompilerEmbedded.Any(ns => IsIn(type.Namespace.FullName, ns));

    private static string AssemblyName(IType type) => type.Assembly.Name.Split(',')[0];

    private static bool IsHost(string ns) => Hosts.Any(host => IsIn(ns, host));

    private static bool IsFramework(string ns) => Frameworks.Any(framework => IsIn(ns, framework));

    private static bool IsIn(string ns, string root) =>
        ns.Equals(root, StringComparison.Ordinal) || ns.StartsWith(root + ".", StringComparison.Ordinal);
}
