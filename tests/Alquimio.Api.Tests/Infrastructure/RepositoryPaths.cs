namespace Alquimio.Api.Tests.Infrastructure;

internal static class RepositoryPaths
{
    /// <summary>Directory that holds <c>Alquimio.slnx</c>.</summary>
    public static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Alquimio.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root (Alquimio.slnx) not found.");
    }
}
