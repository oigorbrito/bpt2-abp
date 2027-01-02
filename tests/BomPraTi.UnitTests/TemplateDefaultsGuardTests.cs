using BomPraTi.Data;
using BomPraTi.Security;
using Microsoft.Extensions.Configuration;
using OpenIddict.Abstractions;
using Xunit;

namespace BomPraTi.UnitTests;

public class TemplateDefaultsGuardTests
{
    // Random per run: stand-ins for values that would come from a secret store.
    private static readonly string RealPassPhrase = "passphrase-" + Guid.NewGuid().ToString("N");
    private static readonly string RealAdminPassword = "Admin-" + Guid.NewGuid().ToString("N") + "!";

    private static IConfiguration Config(params (string Key, string? Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value)))
            .Build();

    [Theory]
    [InlineData("Production")]
    [InlineData("Staging")]
    public void Non_development_refuses_the_committed_template_passphrase(string environment)
    {
        var config = Config((TemplateDefaultsGuard.StringEncryptionPassPhraseKey, "tWeMP0hrde86twp0"));

        var error = Assert.Throws<InvalidOperationException>(() => TemplateDefaultsGuard.EnsureSafe(config, environment, seedingData: false));
        Assert.Contains(TemplateDefaultsGuard.StringEncryptionPassPhraseKey, error.Message);
        Assert.DoesNotContain("tWeMP0hrde86twp0", error.Message);
    }

    [Fact]
    public void Non_development_refuses_a_missing_passphrase_because_abp_falls_back_to_its_public_default()
    {
        Assert.Throws<InvalidOperationException>(() => TemplateDefaultsGuard.EnsureSafe(Config(), "Production", seedingData: false));
        Assert.Throws<InvalidOperationException>(() =>
            TemplateDefaultsGuard.EnsureSafe(Config((TemplateDefaultsGuard.StringEncryptionPassPhraseKey, "gsKnGZ041HLL4IM8")), "Production", seedingData: false));
    }

    [Fact]
    public void Non_development_accepts_real_values()
    {
        var config = Config(
            (TemplateDefaultsGuard.StringEncryptionPassPhraseKey, RealPassPhrase),
            (TemplateDefaultsGuard.AdminPasswordKey, RealAdminPassword));

        TemplateDefaultsGuard.EnsureSafe(config, "Production", seedingData: true);
        Assert.Equal(RealAdminPassword, TemplateDefaultsGuard.ResolveAdminPassword(config, "Production"));
    }

    [Fact]
    public void Seeding_outside_development_requires_a_non_template_admin_password()
    {
        var missing = Config((TemplateDefaultsGuard.StringEncryptionPassPhraseKey, RealPassPhrase));
        var template = Config(
            (TemplateDefaultsGuard.StringEncryptionPassPhraseKey, RealPassPhrase),
            (TemplateDefaultsGuard.AdminPasswordKey, TemplateDefaultsGuard.TemplateAdminPassword));

        // Serving traffic does not need the admin password; seeding does.
        TemplateDefaultsGuard.EnsureSafe(missing, "Production", seedingData: false);
        Assert.Throws<InvalidOperationException>(() => TemplateDefaultsGuard.EnsureSafe(missing, "Production", seedingData: true));
        Assert.Throws<InvalidOperationException>(() => TemplateDefaultsGuard.EnsureSafe(template, "Production", seedingData: true));
        Assert.Throws<InvalidOperationException>(() => TemplateDefaultsGuard.ResolveAdminPassword(missing, "Production"));
    }

    [Fact]
    public void Development_keeps_template_defaults_working()
    {
        var config = Config((TemplateDefaultsGuard.StringEncryptionPassPhraseKey, "tWeMP0hrde86twp0"));

        TemplateDefaultsGuard.EnsureSafe(config, "Development", seedingData: true);
        Assert.Equal(TemplateDefaultsGuard.TemplateAdminPassword, TemplateDefaultsGuard.ResolveAdminPassword(config, "Development"));
        Assert.True(TemplateDefaultsGuard.AllowsTemplateDefaults(config, "Development"));
    }

    [Fact]
    public void Disposable_environment_can_opt_in_explicitly()
    {
        var config = Config(
            (TemplateDefaultsGuard.StringEncryptionPassPhraseKey, "tWeMP0hrde86twp0"),
            (TemplateDefaultsGuard.AllowTemplateDefaultsKey, "true"));

        TemplateDefaultsGuard.EnsureSafe(config, "Staging", seedingData: true);
        Assert.Equal(TemplateDefaultsGuard.TemplateAdminPassword, TemplateDefaultsGuard.ResolveAdminPassword(config, "Staging"));
    }

    [Fact]
    public void Opt_in_flag_set_to_false_does_not_allow_defaults()
    {
        var config = Config(
            (TemplateDefaultsGuard.StringEncryptionPassPhraseKey, "tWeMP0hrde86twp0"),
            (TemplateDefaultsGuard.AllowTemplateDefaultsKey, "false"));

        Assert.False(TemplateDefaultsGuard.AllowsTemplateDefaults(config, "Production"));
        Assert.Throws<InvalidOperationException>(() => TemplateDefaultsGuard.EnsureSafe(config, "Production", seedingData: false));
    }

    [Fact]
    public void Password_grant_is_only_seeded_when_template_defaults_are_allowed()
    {
        Assert.Contains(OpenIddictConstants.GrantTypes.Password, OpenIddictDataSeedContributor.ConsoleClientGrantTypes(allowPasswordGrant: true));

        var restricted = OpenIddictDataSeedContributor.ConsoleClientGrantTypes(allowPasswordGrant: false);
        Assert.DoesNotContain(OpenIddictConstants.GrantTypes.Password, restricted);
        Assert.Contains(OpenIddictConstants.GrantTypes.AuthorizationCode, restricted);
        Assert.Contains(OpenIddictConstants.GrantTypes.RefreshToken, restricted);
    }
}
