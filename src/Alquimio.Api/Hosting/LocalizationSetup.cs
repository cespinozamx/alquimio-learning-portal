using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace Alquimio.Api.Hosting;

internal static class LocalizationSetup
{
    /// <summary>Supported API languages (doc 16 §2); the first one is the default.</summary>
    public static readonly CultureInfo[] SupportedCultures = [new("es-419"), new("en")];

    /// <summary><c>Accept-Language</c> picks es-419 or en; any other language falls back to es-419.</summary>
    public static IServiceCollection AddApiLocalization(this IServiceCollection services)
    {
        services.AddLocalization();
        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(SupportedCultures[0]);
            options.SupportedCultures = SupportedCultures;
            options.SupportedUICultures = SupportedCultures;
            options.FallBackToParentCultures = true;
            options.FallBackToParentUICultures = true;
            options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
        });

        return services;
    }
}
