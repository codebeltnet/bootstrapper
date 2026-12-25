using System;
using System.Threading;
using System.Threading.Tasks;
using Cuemon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Codebelt.Bootstrapper.Console;

/// <summary>
/// Runs a console application once and translates its outcome to a process exit code; shared by <see cref="ConsoleHostedService{TStartup}"/> and <see cref="MinimalConsoleHostedService"/>.
/// </summary>
internal sealed class ConsoleRunner
{
    private const int GeneralFailure = 1;

    private static readonly Action StartedCallbackInvoked = static () => { };
    private static readonly Action<ILogger, string, Exception> RunAsyncAbandoned = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(2001, nameof(RunAsyncAbandoned)), "RunAsync of {TypeFullName} did not end within the time allowed for shutdown and was abandoned.");

    private readonly IHostApplicationLifetime _applicationLifetime;
    private readonly IServiceProvider _provider;
    private readonly IHostLifetimeEvents _events;
    private readonly bool _suppressStatusMessages;
    private Action _onApplicationStarted;
    private bool _failureReported;
    private bool _ranToCompletion;
    private string _typeFullName;
    private Task _runAsyncTask = Task.CompletedTask;

    internal ConsoleRunner(IHostApplicationLifetime applicationLifetime, IServiceProvider provider, IHostLifetimeEvents events)
    {
        _applicationLifetime = applicationLifetime;
        _provider = provider;
        _events = events;
        _suppressStatusMessages = provider.GetService<IOptions<ConsoleLifetimeOptions>>()?.Value.SuppressStatusMessages ?? false;

        // Not by means of OnApplicationStartedCallback, which anyone can replace; the application would then never run and the host would wait forever.
        applicationLifetime.ApplicationStarted.Register(OnApplicationStarted);
    }

    internal ILogger Logger { get; set; }

    /// <summary>
    /// Invokes <paramref name="callback"/> when the host has started, after <see cref="IHostLifetimeEvents.OnApplicationStartedCallback"/>.
    /// </summary>
    internal void OnApplicationStarted(Action callback)
    {
        _onApplicationStarted = callback;
    }

    internal void Run(string typeFullName, Func<IServiceProvider, CancellationToken, Task> runAsync, CancellationToken startCancellationToken)
    {
        _typeFullName = typeFullName;
        _ = RunAndStopApplicationAsync(runAsync, startCancellationToken);
    }

    /// <summary>
    /// Reports that the application could not be run and requests a graceful shutdown.
    /// </summary>
    internal void Fail()
    {
        ReportFailure();
        _applicationLifetime.StopApplication();
    }

    internal async Task StopAsync(CancellationToken cancellationToken)
    {
        // The exit code is not final until RunAsync has ended; the host cancels the token when its shutdown timeout expires.
        await _runAsyncTask.WaitAsync(cancellationToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

        var abandoned = !_runAsyncTask.IsCompleted;
        if (abandoned) { ReportFailure(); }

        if (_suppressStatusMessages || Logger == null) { return; }
        if (abandoned)
        {
            RunAsyncAbandoned(Logger, _typeFullName, null);
        }
        else if (_ranToCompletion && !_failureReported) // may have ended after it was abandoned
        {
            Decorator.EncloseToExpose(Logger).RunAsyncCompleted();
        }
        else
        {
            Decorator.EncloseToExpose(Logger).RunAsyncPrematureEnd();
        }
    }

    internal void LogUnableToActivate(string typeFullName)
    {
        if (!_suppressStatusMessages) { Decorator.EncloseToExpose(Logger).UnableToActivateInstance(typeFullName); }
    }

    private void OnApplicationStarted()
    {
        if (_onApplicationStarted == null) { return; }

        try
        {
            // Invoked from here to precede the application; the lifetime invokes whatever is assigned when its turn comes.
            var startedCallback = _events.OnApplicationStartedCallback;
            _events.OnApplicationStartedCallback = StartedCallbackInvoked;
            startedCallback?.Invoke();
            _onApplicationStarted();
        }
        catch
        {
            Fail(); // the host logs, but otherwise ignores, the exception
            throw;
        }
    }

    private async Task RunAndStopApplicationAsync(Func<IServiceProvider, CancellationToken, Task> runAsync, CancellationToken startCancellationToken)
    {
        // The host disposes the source of the start token once started, so on its own that token never signals a shutdown.
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(startCancellationToken, _applicationLifetime.ApplicationStopping);
        var cancellationToken = cts.Token;

        // Started once assigned, as opposed to Task.Run; the application may stop the host right away, and StopAsync must then find a run to wait for.
        var run = new Task<Task>(() => RunAsync(runAsync, cancellationToken), TaskCreationOptions.DenyChildAttach);
        _runAsyncTask = run.Unwrap();
        run.Start(TaskScheduler.Default);
        await _runAsyncTask.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        _applicationLifetime.StopApplication();
    }

    private async Task RunAsync(Func<IServiceProvider, CancellationToken, Task> runAsync, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!_suppressStatusMessages) { Decorator.EncloseToExpose(Logger).RunAsyncStarted(); }
            await runAsync(_provider, cancellationToken).ConfigureAwait(false);
            _ranToCompletion = true;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Cooperative response to a requested shutdown; not a failure.
        }
        catch (Exception e)
        {
            ReportFailure(); // before logging, which may be suppressed or fail
            if (!_suppressStatusMessages) { Decorator.EncloseToExpose(Logger).FatalErrorActivating(_typeFullName, e); }
        }
    }

    private void ReportFailure()
    {
        // Once per application; an abandoned run may fail when the process has moved on, for example to another host.
        if (_failureReported) { return; }
        _failureReported = true;
        if (Environment.ExitCode == 0) { Environment.ExitCode = GeneralFailure; }
    }
}
