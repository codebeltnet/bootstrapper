using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Codebelt.Bootstrapper.Console;

/// <summary>
/// Provides the base class of a conventional based <c>Startup</c> class for a console application.
/// </summary>
/// <seealso cref="StartupRoot" />
public abstract class ConsoleStartup : StartupRoot
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConsoleStartup"/> class.
    /// </summary>
    /// <param name="configuration">The dependency injected <see cref="IConfiguration" />.</param>
    /// <param name="environment">The dependency injected <see cref="IHostEnvironment" />.</param>
    protected ConsoleStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    /// <summary>
    /// Provides access to previously registered services.
    /// </summary>
    /// <param name="serviceProvider">The <see cref="IServiceProvider"/> to retrieve services from.</param>
    public virtual void ConfigureConsole(IServiceProvider serviceProvider)
    {
    }

    /// <summary>
    /// A convenient method for executing fire-and-forget code.
    /// </summary>
    /// <param name="serviceProvider">The <see cref="IServiceProvider"/> to retrieve services from.</param>
    /// <param name="cancellationToken">Indicates that shutdown of the application has been requested.</param>
    /// <returns>A <see cref="Task"/> that completes when the execution is finished.</returns>
    /// <remarks>
    /// An exception that escapes this method is logged, results in a nonzero process exit code and shuts down the host gracefully. An <see cref="OperationCanceledException"/> is only regarded as
    /// cancellation, and not as a failure, when shutdown has been requested. Assign <see cref="System.Environment.ExitCode"/> to report an application-defined exit code.
    /// To request shutdown from within this method, call <see cref="IHostApplicationLifetime.StopApplication"/>. Do not await <see cref="IHost.StopAsync"/>; the host waits for this method to end, so
    /// neither would complete until <see cref="HostOptions.ShutdownTimeout"/> expires, which is reported as a failure.
    /// </remarks>
    public abstract Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken);
}
