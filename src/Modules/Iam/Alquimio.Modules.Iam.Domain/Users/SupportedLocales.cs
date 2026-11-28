namespace Alquimio.Modules.Iam.Domain.Users;

/// <summary>Locales a user may prefer (NFR-I18N-04: extended by migration, never by data alone).</summary>
public static class SupportedLocales
{
    public const int MaxLength = 10;
    public const string SpanishLatinAmerica = "es-419";
    public const string English = "en";
    public const string Default = SpanishLatinAmerica;

    public static IReadOnlyList<string> All { get; } = [SpanishLatinAmerica, English];

    public static bool IsSupported(string? locale) => locale is not null && All.Contains(locale, StringComparer.Ordinal);
}
