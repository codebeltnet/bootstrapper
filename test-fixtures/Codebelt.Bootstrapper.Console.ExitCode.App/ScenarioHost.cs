using System;
using System.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Codebelt.Bootstrapper.Console.ExitCode.App;

/// <summary>
/// Composes a host for the programming model (<c>--model=minimal|startup</c>) and scenario (<c>--scenario=name</c>) given on the command line.
/// </summary>
public static class ScenarioHost
{
    private static readonly CancellationTokenSource Caller = new();

    /// <summary>
    /// The token the entry point passes to the host, equivalent to a caller-imposed deadline.
    /// </summary>
    public static CancellationToken CallerToken => Caller.Token;

    internal static void CancelCaller() => Caller.Cancel();

    public static IHost Create(string[] args)
    {
        var configuration = new ConfigurationBuilder().AddCommandLine(args).Build();
        var host = configuration["model"] == "minimal" ? CreateMinimal(args, configuration) : CreateStartup(args, configuration);

        var events = host.Services.GetRequiredService<IHostLifetimeEvents>();
        events.OnApplicationStoppingCallback += () => System.Console.WriteLine("lifetime: stopping");
        events.OnApplicationStoppedCallback += () => System.Console.WriteLine("lifetime: stopped");
        switch (configuration["scenario"])
        {
            case "started-callback-throws":
                events.OnApplicationStartedCallback += () => throw new InvalidOperationException("Simulated failure in started callback.");
                break;
            case "stop-in-started-callback":
                events.OnApplicationStartedCallback += host.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication;
                break;
        }

        return host;
    }

    private static IHost CreateMinimal(string[] args, IConfiguration configuration)
    {
        var builder = ScenarioMinimalProgram.CreateBuilder(args);
        ConfigureServices(builder.Services, configuration);
        switch (configuration["scenario"])
        {
            case "null-instance":
                builder.Services.AddSingleton<IProgramFactory>(new ScenarioProgramFactory(() => null));
                break;
            case "factory-throws":
                builder.Services.AddSingleton<IProgramFactory>(new ScenarioProgramFactory(() => throw new InvalidOperationException("Simulated failure in factory.")));
                break;
        }
        return builder.Build();
    }

    private static IHost CreateStartup(string[] args, IConfiguration configuration)
    {
        return ScenarioStartupProgram.CreateBuilder(args)
            .ConfigureServices(services =>
            {
                ConfigureServices(services, configuration);
                switch (configuration["scenario"])
                {
                    case "null-instance":
                        services.AddSingleton<IStartupFactory<ScenarioStartup>>(new ScenarioStartupFactory(() => null));
                        break;
                    case "factory-throws":
                        services.AddSingleton<IStartupFactory<ScenarioStartup>>(new ScenarioStartupFactory(() => throw new InvalidOperationException("Simulated failure in factory.")));
                        break;
                }
            })
            .Build();
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Registered after the console hosted service, hence stopped before it.
        services.AddSingleton<ScenarioProbe>();
        services.AddHostedService(provider => provider.GetRequiredService<ScenarioProbe>());

        // Unless specified, far beyond the limit enforced by the tests, so a shutdown that waits in vain is reported as a hang.
        services.Configure<HostOptions>(options => options.ShutdownTimeout = configuration.GetValue("shutdown-timeout", TimeSpan.FromMinutes(10)));

        if (configuration["quiet"] == "true")
        {
            services.Configure<ConsoleLifetimeOptions>(options => options.SuppressStatusMessages = true);
            services.AddLogging(logging => logging.ClearProviders());
        }

        switch (configuration["scenario"])
        {
            case "logger-throws":
                services.AddLogging(logging => logging.ClearProviders().AddProvider(new ScenarioLoggerProvider(() => throw new InvalidOperationException("Simulated failure in logger."))));
                break;
            case "throw-after-abandonment":
                services.AddLogging(logging => logging.ClearProviders().AddProvider(new ScenarioLoggerProvider(ScenarioApplication.FatalErrorLogged.SetResult)));
                break;
        }
    }
}
