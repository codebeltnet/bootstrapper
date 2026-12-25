using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Codebelt.Bootstrapper.Console;

/// <summary>
/// Provides a console application that is managed by its host.
/// </summary>
/// <remarks>
/// The process exit code is left untouched when <c>RunAsync</c> completes or is canceled by a requested shutdown. When an exception escapes <c>RunAsync</c>, or the application
/// cannot be activated once the host has started, <see cref="Environment.ExitCode"/> is set to 1 unless a nonzero value has already been assigned, and the host is shut down gracefully.
/// The same applies when <c>RunAsync</c> has not ended by the time <see cref="HostOptions.ShutdownTimeout"/> expires.
/// <see cref="Environment.ExitCode"/> applies to the entire process and is superseded by a value returned from the entry point.
/// </remarks>
/// <seealso cref="IHostedService" />
public class MinimalConsoleHostedService : IHostedService
{
    private readonly IProgramFactory _factory;
    private readonly IServiceProvider _provider;
    private readonly ConsoleRunner _runner;

    /// <summary>
    /// Initializes a new instance of the <see cref="MinimalConsoleHostedService"/> class.
    /// </summary>
    /// <param name="factory">The dependency injected <see cref="IProgramFactory"/>.</param>
    /// <param name="applicationLifetime">The dependency injected <see cref="IHostApplicationLifetime"/>.</param>
    /// <param name="provider">The dependency injected <see cref="IServiceProvider"/>.</param>
    /// <param name="events">The dependency injected <see cref="IHostLifetimeEvents"/>.</param>
    public MinimalConsoleHostedService(IProgramFactory factory, IHostApplicationLifetime applicationLifetime, IServiceProvider provider, IHostLifetimeEvents events)
    {
        _factory = factory;
        _provider = provider;
        _runner = new ConsoleRunner(applicationLifetime, provider, events);
    }

    /// <summary>
    /// Triggered when the application host is ready to start the service.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the start process has been aborted.</param>
    /// <returns>A <see cref="Task" /> that represents the asynchronous operation.</returns>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _runner.OnApplicationStarted(() => StartRunAsync(cancellationToken));

        return Task.CompletedTask;
    }

    private void StartRunAsync(CancellationToken cancellationToken)
    {
        MinimalConsoleProgram program = _factory.Instance;
        Type programType = program?.GetType() ?? typeof(MinimalConsoleProgram);

        _runner.Logger = ResolveLogger(programType);
        if (program != null)
        {
            _runner.Run(programType.FullName, program.RunAsync, cancellationToken);
        }
        else
        {
            _runner.LogUnableToActivate(programType.FullName);
            _runner.Fail();
        }
    }

    private ILogger ResolveLogger(Type programType)
    {
        Type loggerType = typeof(ILogger<>).MakeGenericType(programType);
        return _provider.GetRequiredService(loggerType) as ILogger;
    }

    /// <summary>
    /// Triggered when the application host is performing a graceful shutdown.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the shutdown process should no longer be graceful.</param>
    /// <returns>A <see cref="Task" /> that represents the asynchronous operation.</returns>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        return _runner.StopAsync(cancellationToken);
    }
}
