using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Codebelt.Bootstrapper.Console.ExitCode.App;

/// <summary>
/// The application logic shared by both console programming models.
/// </summary>
internal static class ScenarioApplication
{
    /// <summary>
    /// Completed by the entry point to let a run, which the host has abandoned, continue.
    /// </summary>
    internal static readonly TaskCompletionSource AbandonedRun = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Completed once a fatal error has been logged.
    /// </summary>
    internal static readonly TaskCompletionSource FatalErrorLogged = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public static Task RunAsync(IServiceProvider provider, CancellationToken cancellationToken)
    {
        System.Console.WriteLine("application: running");
        switch (provider.GetRequiredService<IConfiguration>()["scenario"])
        {
            case "success":
            case "started-callback-replaced":
            case "started-callback-replaced-late":
            case "started-callback-removed":
                return Task.CompletedTask;
            case "success-with-exit-code":
                Environment.ExitCode = 42;
                return Task.CompletedTask;
            case "throw-synchronously":
            case "logger-throws":
                throw new NotImplementedException("Simulated synchronous failure.");
            case "throw-asynchronously":
                return ThrowAsync();
            case "throw-with-exit-code":
                Environment.ExitCode = 42;
                return ThrowAsync();
            case "throw-unrelated-cancellation":
                return ThrowUnrelatedCancellationAsync();
            case "throw-after-shutdown-request":
                return ThrowAfterShutdownRequestAsync(provider);
            case "cancel-by-shutdown-request":
                RequestShutdown(provider);
                return WaitForCancellationAsync(cancellationToken);
            case "complete-after-shutdown-request":
                RequestShutdown(provider);
                return Task.CompletedTask;
            case "ignore-shutdown-request":
                RequestShutdown(provider);
                return Task.Delay(Timeout.Infinite, CancellationToken.None);
            case "ignore-shutdown-request-with-exit-code":
                Environment.ExitCode = 42;
                RequestShutdown(provider);
                return Task.Delay(Timeout.Infinite, CancellationToken.None);
            case "throw-after-abandonment":
                RequestShutdown(provider);
                return ThrowAfterAbandonmentAsync();
            case "await-host-stop":
                return provider.GetRequiredService<IHost>().StopAsync(CancellationToken.None);
            case "cancel-with-exit-code":
                Environment.ExitCode = 42;
                RequestShutdown(provider);
                return WaitForCancellationAsync(cancellationToken);
            case "cancel-by-caller":
                _ = Task.Run(ScenarioHost.CancelCaller, CancellationToken.None);
                return WaitForCancellationAsync(cancellationToken);
            case "cancel-by-signal":
                System.Console.WriteLine("application: awaiting signal");
                return WaitForCancellationAsync(cancellationToken);
            default:
                throw new NotSupportedException("Unknown scenario.");
        }
    }

    private static void RequestShutdown(IServiceProvider provider)
    {
        provider.GetRequiredService<IHostApplicationLifetime>().StopApplication();
    }

    private static async Task ThrowAsync()
    {
        await Task.Yield();
        throw new NotImplementedException("Simulated asynchronous failure.");
    }

    private static async Task ThrowUnrelatedCancellationAsync()
    {
        using var unrelated = new CancellationTokenSource();
        await unrelated.CancelAsync();
        await Task.Delay(Timeout.Infinite, unrelated.Token);
    }

    private static async Task ThrowAfterShutdownRequestAsync(IServiceProvider provider)
    {
        var probe = provider.GetRequiredService<ScenarioProbe>();
        RequestShutdown(provider);
        await probe.StopStarted;
        await ThrowAsync();
    }

    private static async Task ThrowAfterAbandonmentAsync()
    {
        await AbandonedRun.Task;
        await ThrowAsync();
    }

    private static async Task WaitForCancellationAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            System.Console.WriteLine("application: canceled");
            throw;
        }
    }
}
