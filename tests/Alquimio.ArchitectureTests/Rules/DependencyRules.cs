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
    private const string Host = "Alquimio.Api";

    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Endpoints", "Contracts"];
    private static readonly string[] Frameworks = ["Microsoft.AspNetCore", "Microsoft.EntityFrameworkCore", "Azure"];

    // Parts of the BCL that mean I/O or data access: they belong in Infrastructure, not in Domain/Application/Contracts.
    private static readonly string[] BclIo = ["System.Data", "System.Net.Http", "System.Net.Sockets"];

    // Attributes the compiler embeds in every assembly.
    private static readonly string[] CompilerEmbedded = ["Microsoft.CodeAnalysis", "System.Runtime.CompilerServices"];

    /// <summary>A module may use another module only through its Contracts, and never the host.</summary>
    public static IReadOnlyList<string> ModuleBoundaryViolations(Architecture architecture) =>
        Find(architecture, (source, target) =>
            Module(source) is { } from
            && (IsIn(target, Host) || (Module(target) is { } to && from.Name != to.Name && to.Layer != "Contracts")));

    /// <summary>
    /// Allowlists for the inner layers (Domain, Application, Contracts); Infrastructure must not use its Endpoints.
    /// Endpoints may wire Infrastructure (they host the module's composition root).
    /// </summary>
    public static IReadOnlyList<string> LayerViolations(Architecture architecture) =>
        Find(architecture, (source, target) => Module(source) is { } from && from.Layer switch
        {
            "Domain" => !IsAllowedForInnerLayer(from, target, ["Domain", "Contracts"]),
            "Application" => !IsAllowedForInnerLayer(from, target, ["Domain", "Application", "Contracts"]),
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

    /// <summary>BuildingBlocks never depend on modules or the host; the framework-free part has no framework either.</summary>
    public static IReadOnlyList<string> BuildingBlocksViolations(Architecture architecture) =>
        Find(architecture, (source, target) =>
            IsIn(source, BuildingBlocks) && (IsIn(target, ModulesRoot) || IsIn(target, Host)
                                             || (!IsIn(source, BuildingBlocksWeb) && IsFramework(target))));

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
            return !IsIn(target, BuildingBlocksWeb);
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

    private static bool IsFramework(string ns) => Frameworks.Any(framework => IsIn(ns, framework));

    private static bool IsIn(string ns, string root) =>
        ns.Equals(root, StringComparison.Ordinal) || ns.StartsWith(root + ".", StringComparison.Ordinal);
}
