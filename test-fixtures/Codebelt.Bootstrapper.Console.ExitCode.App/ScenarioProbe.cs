using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Codebelt.Bootstrapper.Console.ExitCode.App;

/// <summary>
/// Reports that hosted services are stopped and that the service provider disposes its resources; interferes with the start of the host when the scenario says so.
/// </summary>
internal sealed class ScenarioProbe(IConfiguration configuration, IHostLifetimeEvents events, IHostApplicationLifetime applicationLifetime) : IHostedService, IDisposable
{
    private bool _disposed;
    private readonly TaskCompletionSource _stopStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task StopStarted => _stopStarted.Task;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        switch (configuration["scenario"])
        {
            case "started-callback-replaced":
                events.OnApplicationStartedCallback = () => System.Console.WriteLine("callback: started");
                break;
            case "started-callback-replaced-late":
                applicationLifetime.ApplicationStarted.Register(() => events.OnApplicationStartedCallback = () => System.Console.WriteLine("callback: started"));
                break;
            case "started-callback-removed":
                events.OnApplicationStartedCallback = null;
                break;
            case "stop-while-starting":
                applicationLifetime.StopApplication();
                break;
        }
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _stopStarted.TrySetResult();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_disposed) { return; }
        _disposed = true;
        System.Console.WriteLine("resource: disposed");
    }
}

/// <summary>
/// Invokes a callback when a fatal error is logged.
/// </summary>
internal sealed class ScenarioLoggerProvider(Action onFatalError) : ILoggerProvider, ILogger
{
    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (logLevel == LogLevel.Critical) { onFatalError(); }
    }

    public void Dispose()
    {
    }
}
