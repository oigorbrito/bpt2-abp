using BomPraTi.Data;
using BomPraTi.Menus;
using BomPraTi.Security;
using Serilog;
using Serilog.Events;
using Volo.Abp.Data;
using Volo.Abp.UI.Navigation;

namespace BomPraTi;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        // https://www.npgsql.org/efcore/release-notes/6.0.html#opting-out-of-the-new-timestamp-mapping-logic
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var loggerConfiguration = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Debug()
#else
            .MinimumLevel.Information()
#endif
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Async(c => c.Console());

        // Containers log to stdout only; a file inside the container is lost on restart and grows unbounded.
        if (!IsRunningInContainer())
        {
            loggerConfiguration.WriteTo.Async(c => c.File("Logs/logs.txt"));
        }

        if (IsMigrateDatabase(args))
        {
            loggerConfiguration.MinimumLevel.Override("Volo.Abp", LogEventLevel.Warning);
            loggerConfiguration.MinimumLevel.Override("Microsoft", LogEventLevel.Warning);
        }

        Log.Logger = loggerConfiguration.CreateLogger();

        try
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog();
            if (IsMigrateDatabase(args))
            {
                builder.Services.AddDataMigrationEnvironment();
            }

            await builder.AddApplicationAsync<BomPraTiModule>();
            builder.Services.Configure<AbpNavigationOptions>(options =>
            {
                options.MenuContributors.Add(new BomPraTiMenuContributor());
            });
            ConfigureApiCookieChallenges(builder.Services);

            var app = builder.Build();

            // After Build(): EF Core design-time tooling stops the host at Build(), so it never reaches this guard.
            TemplateDefaultsGuard.EnsureSafe(app.Configuration, app.Environment.EnvironmentName, IsMigrateDatabase(args));

            await app.InitializeApplicationAsync();

            if (IsMigrateDatabase(args))
            {
                await app.Services.GetRequiredService<BomPraTiDbMigrationService>().MigrateAsync();
                return 0;
            }

            Log.Information("Starting BomPraTi.");
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "BomPraTi terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static void ConfigureApiCookieChallenges(IServiceCollection services)
    {
        services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };

            options.Events.OnRedirectToAccessDenied = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };
        });
    }

    private static bool IsRunningInContainer()
    {
        // Set by the official .NET container images (mcr.microsoft.com/dotnet/*).
        return string.Equals(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"), "true", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsMigrateDatabase(string[] args)
    {
        return args.Any(x => x.Contains("--migrate-database", StringComparison.OrdinalIgnoreCase));
    }
}
