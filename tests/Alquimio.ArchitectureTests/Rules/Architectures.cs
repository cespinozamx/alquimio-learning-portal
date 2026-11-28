using Assembly = System.Reflection.Assembly;
using Alquimio.BuildingBlocks.Identifiers;
using Alquimio.Modules.Alpha.Domain;
using Architecture = ArchUnitNET.Domain.Architecture;
using ArchUnitNET.Loader;

namespace Alquimio.ArchitectureTests.Rules;

/// <summary>The assemblies each rule runs against.</summary>
internal static class Architectures
{
    private const string AssemblyPrefix = "Alquimio.";

    /// <summary>
    /// Everything the hosts ship: the API and the worker (ST-1.13), and every Alquimio assembly they reference (modules
    /// included).
    /// </summary>
    public static IReadOnlyList<Assembly> PlatformAssemblies { get; } =
        ReferenceClosure(typeof(Program).Assembly)
            .Concat(ReferenceClosure(typeof(Alquimio.Worker.WorkerHost).Assembly))
            .Append(typeof(IIdGenerator).Assembly)
            .DistinctBy(assembly => assembly.FullName)
            .ToList();

    public static Architecture Platform { get; } = Load(PlatformAssemblies);

    /// <summary>Deliberate violations, used to prove each rule fails.</summary>
    public static Architecture Fixtures { get; } = Load([typeof(AlphaItem).Assembly]);

    /// <summary>Directory that holds <c>Alquimio.slnx</c>.</summary>
    public static string RepositoryRoot { get; } = FindRepositoryRoot();

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Alquimio.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root (Alquimio.slnx) not found.");
    }

    private static Architecture Load(IEnumerable<Assembly> assemblies) =>
        new ArchLoader().LoadAssemblies([.. assemblies]).Build();

    private static List<Assembly> ReferenceClosure(Assembly root)
    {
        var found = new Dictionary<string, Assembly>(StringComparer.Ordinal) { [root.GetName().Name!] = root };
        var pending = new Queue<Assembly>([root]);
        while (pending.TryDequeue(out var assembly))
        {
            foreach (var reference in assembly.GetReferencedAssemblies())
            {
                if (reference.Name is { } name && name.StartsWith(AssemblyPrefix, StringComparison.Ordinal) && !found.ContainsKey(name))
                {
                    var loaded = Assembly.Load(reference);
                    found[name] = loaded;
                    pending.Enqueue(loaded);
                }
            }
        }

        return [.. found.Values];
    }
}
