using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Codebelt.Bootstrapper.Console.ExitCode.App;

internal sealed class ScenarioStartupProgram : ConsoleProgram<ScenarioStartup>
{
    internal static IHostBuilder CreateBuilder(string[] args) => CreateHostBuilder(args);
}

public sealed class ScenarioStartup : ConsoleStartup
{
    public ScenarioStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
        if (configuration["scenario"] == "constructor-throws") { throw new InvalidOperationException("Simulated failure in constructor."); }
    }

    public override void ConfigureServices(IServiceCollection services)
    {
    }

    public override void ConfigureConsole(IServiceProvider serviceProvider)
    {
        if (Configuration["scenario"] == "configure-throws") { throw new InvalidOperationException("Simulated failure in ConfigureConsole."); }
    }

    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken) => ScenarioApplication.RunAsync(serviceProvider, cancellationToken);
}

internal sealed class ScenarioStartupFactory(Func<ScenarioStartup?> factory) : IStartupFactory<ScenarioStartup>
{
    public ScenarioStartup Instance => factory()!;
}
