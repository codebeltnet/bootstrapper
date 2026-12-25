using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Codebelt.Bootstrapper.Console.ExitCode.App;

public sealed class ScenarioMinimalProgram : MinimalConsoleProgram<ScenarioMinimalProgram>
{
    public ScenarioMinimalProgram()
    {
        // Activated by ProgramFactory before any configuration is available.
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "--scenario=constructor-throws") >= 0) { throw new InvalidOperationException("Simulated failure in constructor."); }
    }

    internal static HostApplicationBuilder CreateBuilder(string[] args) => CreateHostBuilder(args);

    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken) => ScenarioApplication.RunAsync(serviceProvider, cancellationToken);
}

internal sealed class ScenarioProgramFactory(Func<MinimalConsoleProgram?> factory) : IProgramFactory
{
    public MinimalConsoleProgram Instance => factory()!;
}
