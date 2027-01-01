using Volo.Abp.Identity;

namespace BomPraTi.Security;

/// <summary>
/// Refuses to run outside Development with the well-known secrets shipped by the ABP
/// application template (and by this repository's appsettings.json), unless the
/// environment explicitly declares itself disposable with
/// <c>Security:AllowTemplateDefaults=true</c>.
/// </summary>
public static class TemplateDefaultsGuard
{
    public const string AllowTemplateDefaultsKey = "Security:AllowTemplateDefaults";
    public const string StringEncryptionPassPhraseKey = "StringEncryption:DefaultPassPhrase";
    // Configuration key names, not credentials.
    public const string AdminPasswordKey = "App:AdminPassword";

    /// <summary>
    /// The ABP template's public admin password, taken from ABP itself rather than repeated here; it is
    /// rejected outside Development and only used as the local/CI seed value.
    /// </summary>
    public const string TemplateAdminPassword = IdentityDataSeedContributor.AdminPasswordDefaultValue;

    // "tWeMP0hrde86twp0": value committed in appsettings.json by the template.
    // "gsKnGZ041HLL4IM8": AbpStringEncryptionOptions default when the key is missing.
    private static readonly string[] KnownStringEncryptionPassPhrases =
    [
        "tWeMP0hrde86twp0",
        "gsKnGZ041HLL4IM8",
    ];

    /// <summary>
    /// True when template defaults are acceptable: Development, or an explicit opt-in
    /// for a disposable environment.
    /// </summary>
    public static bool AllowsTemplateDefaults(IConfiguration configuration, string environmentName)
    {
        return string.Equals(environmentName, Environments.Development, StringComparison.OrdinalIgnoreCase)
            || configuration.GetValue<bool>(AllowTemplateDefaultsKey);
    }

    /// <summary>
    /// Returns the configuration keys that still carry template defaults. Values are never included.
    /// </summary>
    public static IReadOnlyList<string> FindViolations(IConfiguration configuration, bool seedingData)
    {
        var violations = new List<string>();

        var passPhrase = configuration[StringEncryptionPassPhraseKey];
        if (string.IsNullOrWhiteSpace(passPhrase)
            || KnownStringEncryptionPassPhrases.Contains(passPhrase, StringComparer.Ordinal))
        {
            violations.Add(StringEncryptionPassPhraseKey);
        }

        if (seedingData)
        {
            var adminPassword = configuration[AdminPasswordKey];
            if (string.IsNullOrWhiteSpace(adminPassword)
                || string.Equals(adminPassword, TemplateAdminPassword, StringComparison.Ordinal))
            {
                violations.Add(AdminPasswordKey);
            }
        }

        return violations;
    }

    /// <summary>
    /// Throws when a non-Development environment without the explicit opt-in still uses template defaults.
    /// </summary>
    public static void EnsureSafe(IConfiguration configuration, string environmentName, bool seedingData)
    {
        if (AllowsTemplateDefaults(configuration, environmentName))
        {
            return;
        }

        var violations = FindViolations(configuration, seedingData);
        if (violations.Count == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Refusing to start in environment '{environmentName}' with ABP template defaults for: "
            + string.Join(", ", violations)
            + ". Provide real values (for example via environment variables "
            + string.Join(", ", violations.Select(key => key.Replace(":", "__", StringComparison.Ordinal)))
            + ") or, for a disposable environment only, set "
            + AllowTemplateDefaultsKey.Replace(":", "__", StringComparison.Ordinal)
            + "=true.");
    }

    /// <summary>
    /// Admin password used by the data seed: the configured value, or the template value where allowed.
    /// </summary>
    public static string ResolveAdminPassword(IConfiguration configuration, string environmentName)
    {
        var configured = configuration[AdminPasswordKey];
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        if (AllowsTemplateDefaults(configuration, environmentName))
        {
            return TemplateAdminPassword;
        }

        throw new InvalidOperationException(
            $"{AdminPasswordKey} is required to seed data outside Development.");
    }
}
