using Alquimio.ArchitectureTests.Rules;

namespace Alquimio.ArchitectureTests;

// ST-1.10 / NFR-MNT-02 / ADR-001: illegal references fail the build (the test step of the CI gate).
public sealed class DependencyRuleTests
{
    [Fact(DisplayName = "ST-1.10 the platform architecture covers the host and the building blocks, not the fixtures")]
    public void ST_1_10_platform_architecture_scope()
    {
        var names = Architectures.PlatformAssemblies.Select(a => a.GetName().Name).ToList();

        names.ShouldContain("Alquimio.Api");
        names.ShouldContain("Alquimio.BuildingBlocks");
        names.ShouldContain("Alquimio.BuildingBlocks.Web");
        names.ShouldNotContain("Alquimio.ArchitectureFixtures");
    }

    [Fact(DisplayName = "ST-1.10 modules reference each other only through published contracts")]
    public void ST_1_10_modules_reference_each_other_only_through_contracts() =>
        DependencyRules.ModuleBoundaryViolations(Architectures.Platform).ShouldBeEmpty();

    [Fact(DisplayName = "ST-1.10 module layers follow Clean Architecture")]
    public void ST_1_10_module_layers_follow_clean_architecture() =>
        DependencyRules.LayerViolations(Architectures.Platform).ShouldBeEmpty();

    [Fact(DisplayName = "ST-1.10 building blocks stay independent of modules, host and (pure part) frameworks")]
    public void ST_1_10_building_blocks_stay_independent() =>
        DependencyRules.BuildingBlocksViolations(Architectures.Platform).ShouldBeEmpty();

    [Fact(DisplayName = "ST-1.10 the boundary rule flags a cross-module reference and allows contracts")]
    public void ST_1_10_boundary_rule_detects_cross_module_reference()
    {
        var violations = DependencyRules.ModuleBoundaryViolations(Architectures.Fixtures);

        violations.ShouldContain(v => v.StartsWith("Alquimio.Modules.Beta.Application.ViolatesModuleBoundary -> Alquimio.Modules.Alpha.Domain.AlphaItem", StringComparison.Ordinal));
        violations.ShouldNotContain(v => v.Contains("AllowedContractReference", StringComparison.Ordinal));
    }

    [Fact(DisplayName = "ST-1.10 the layer rule flags a framework in Domain and a contract that leaks Domain")]
    public void ST_1_10_layer_rule_detects_violations()
    {
        var violations = DependencyRules.LayerViolations(Architectures.Fixtures);

        violations.ShouldContain(v => v.StartsWith("Alquimio.Modules.Beta.Domain.ViolatesPureDomain -> Microsoft.AspNetCore.Http.HttpContext", StringComparison.Ordinal));
        violations.ShouldContain(v => v.StartsWith("Alquimio.Modules.Beta.Contracts.ViolatesStandaloneContract -> Alquimio.Modules.Beta.Domain.ViolatesPureDomain", StringComparison.Ordinal));
    }

    [Theory(DisplayName = "ST-1.10 the boundary rule sees every kind of dependency")]
    [InlineData("ViolatesViaGenericArgument", "Alquimio.Modules.Alpha.Domain.AlphaItem")]
    [InlineData("ViolatesViaBaseType", "Alquimio.Modules.Alpha.Domain.AlphaBase")]
    [InlineData("ViolatesViaMarker", "Alquimio.Modules.Alpha.Domain.AlphaMarkerAttribute")]
    [InlineData("ViolatesViaMethodBody", "Alquimio.Modules.Alpha.Domain.AlphaItem")]
    [InlineData("ViolatesViaOtherInfrastructure", "Alquimio.Modules.Alpha.Infrastructure.AlphaRepository")]
    public void ST_1_10_boundary_rule_sees_every_dependency_kind(string sourceType, string target) =>
        DependencyRules.ModuleBoundaryViolations(Architectures.Fixtures)
            .ShouldContain($"Alquimio.Modules.Beta.Application.{sourceType} -> {target}");

    [Theory(DisplayName = "ST-1.10 the layer rule flags allowlist and layer violations")]
    [InlineData("Alquimio.Modules.Beta.Application.ViolatesApplicationAllowlist -> Microsoft.Extensions.DependencyInjection.IServiceCollection")]
    [InlineData("Alquimio.Modules.Beta.Domain.ViolatesDomainLogging -> Microsoft.Extensions.Logging.ILogger")]
    [InlineData("Alquimio.Modules.Beta.Application.ViolatesApplicationIo -> System.Net.Http.HttpClient")]
    [InlineData("Alquimio.Modules.Beta.Infrastructure.ViolatesInfrastructureToEndpoints -> Alquimio.Modules.Beta.Endpoints.BetaEndpoint")]
    public void ST_1_10_layer_rule_flags_allowlist_and_layer_violations(string violation) =>
        DependencyRules.LayerViolations(Architectures.Fixtures).ShouldContain(violation);

    [Fact(DisplayName = "ST-1.10 the layer rule allows the BCL, BuildingBlocks and published contracts")]
    public void ST_1_10_layer_rule_allows_permitted_dependencies() =>
        DependencyRules.LayerViolations(Architectures.Fixtures)
            .ShouldNotContain(v => v.Contains("AllowedContractReference", StringComparison.Ordinal)
                                   || v.Contains("-> System.Guid", StringComparison.Ordinal));

    [Fact(DisplayName = "ST-1.11 the persistence building block may use EF Core but not ASP.NET Core")]
    public void ST_1_11_persistence_building_block_uses_ef_core_only() =>
        DependencyRules.BuildingBlocksViolations(Architectures.Fixtures).ShouldContain(
            "Alquimio.BuildingBlocks.Persistence.FixtureLeak.ViolatesPersistenceFrameworks -> Microsoft.AspNetCore.Http.HttpContext");

    [Fact(DisplayName = "ST-1.11 inner module layers may not use the persistence building block")]
    public void ST_1_11_inner_layers_may_not_use_persistence_building_block() =>
        DependencyRules.LayerViolations(Architectures.Fixtures).ShouldContain(
            "Alquimio.Modules.Beta.Domain.ViolatesDomainPersistence -> Alquimio.BuildingBlocks.Persistence.FixtureLeak.PersistenceHelper");

    [Fact(DisplayName = "ST-1.11 the Application layer may log through Microsoft.Extensions.Logging (D-24)")]
    public void ST_1_11_application_layer_may_use_logging_abstractions() =>
        DependencyRules.LayerViolations(Architectures.Fixtures)
            .ShouldNotContain(v => v.StartsWith("Alquimio.Modules.Beta.Application.AllowedApplicationLogging ", StringComparison.Ordinal));

    [Fact(DisplayName = "ST-1.10 every module type lives in a layer namespace")]
    public void ST_1_10_module_types_live_in_layer_namespaces()
    {
        DependencyRules.LayerNamespaceViolations(Architectures.Platform).ShouldBeEmpty();
        DependencyRules.LayerNamespaceViolations(Architectures.Fixtures).ShouldBe(["Alquimio.Modules.Beta.ViolatesLayerNamespace"]);
    }

    [Theory(DisplayName = "ST-1.10 a module assembly must use its own namespace")]
    [InlineData("Alquimio.Modules.Iam.Domain", "Alquimio.Modules.Iam.Domain.Users", true)]
    [InlineData("Alquimio.Modules.Iam.Domain", "Alquimio.Iam.Domain", false)]
    [InlineData("Alquimio.Modules.Iam.Domain", "Alquimio.Modules.Iam.DomainExtras", false)]
    [InlineData("Alquimio.Api", "Alquimio.Api.Hosting", true)]
    public void ST_1_10_module_assembly_namespace_rule(string assembly, string ns, bool expected) =>
        DependencyRules.IsNamespaceAllowedForAssembly(assembly, ns).ShouldBe(expected);

    [Fact(DisplayName = "ST-1.10 every module project under src/Modules is part of the analysed platform")]
    public void ST_1_10_every_module_project_is_analysed()
    {
        var modules = Path.Combine(Architectures.RepositoryRoot, "src", "Modules");
        var projects = Directory.Exists(modules)
            ? Directory.EnumerateFiles(modules, "*.csproj", SearchOption.AllDirectories).Select(Path.GetFileNameWithoutExtension)
            : [];
        var analysed = Architectures.PlatformAssemblies.Select(a => a.GetName().Name).ToHashSet(StringComparer.Ordinal);

        projects.Where(project => !analysed.Contains(project)).ShouldBeEmpty(
            "Module projects not referenced (directly or transitively) by Alquimio.Api escape the architecture rules.");
    }

    [Fact(DisplayName = "ST-1.10 the building-blocks rule flags a framework dependency in the pure part")]
    public void ST_1_10_building_blocks_rule_detects_framework_dependency() =>
        DependencyRules.BuildingBlocksViolations(Architectures.Fixtures).ShouldContain(v =>
            v.StartsWith("Alquimio.BuildingBlocks.FixtureLeak.ViolatesFrameworkFreeBuildingBlocks -> Microsoft.AspNetCore.Http.HttpContext", StringComparison.Ordinal));
}
