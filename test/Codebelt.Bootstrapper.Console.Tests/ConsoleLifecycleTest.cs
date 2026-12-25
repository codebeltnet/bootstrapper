using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Extensions.Xunit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Codebelt.Bootstrapper.Console;

/// <summary>
/// Verifies the lifecycle shared by both console programming models.
/// </summary>
public abstract class ConsoleLifecycleTest : Test
{
    private static readonly TimeSpan HangLimit = TimeSpan.FromSeconds(30);

    protected ConsoleLifecycleTest(ITestOutputHelper output) : base(output)
    {
    }

    internal abstract IHostedService CreateSut(Func<CancellationToken, Task> runAsync, IHostApplicationLifetime applicationLifetime, IServiceProvider provider, IHostLifetimeEvents events);

    [Fact]
    public async Task RunAsync_ShouldBeCanceled_WhenApplicationIsStopping()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime);
        var running = new TaskCompletionSource<CancellationToken>(TaskCreationOptions.RunContinuationsAsynchronously);
        var sut = CreateSut(cancellationToken =>
        {
            running.SetResult(cancellationToken);
            return Task.Delay(Timeout.Infinite, cancellationToken);
        }, applicationLifetime, provider, events);

        using (var start = new CancellationTokenSource())
        {
            await sut.StartAsync(start.Token);
            applicationLifetime.NotifyStarted();
        } // the host likewise disposes the source once started

        var cancellationToken = await running.Task.WaitAsync(HangLimit);
        Assert.False(cancellationToken.IsCancellationRequested);

        applicationLifetime.StopApplication();
        await sut.StopAsync(CancellationToken.None).WaitAsync(HangLimit);

        Assert.True(cancellationToken.IsCancellationRequested);
    }

    [Fact]
    public async Task StopAsync_ShouldNotComplete_UntilRunAsyncHasEnded()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime);
        var cleanup = new TaskCompletionSource();
        var sut = CreateSut(_ => cleanup.Task, applicationLifetime, provider, events);

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();
        var stop = sut.StopAsync(CancellationToken.None);

        Assert.False(stop.IsCompleted);

        cleanup.SetResult();
        await stop.WaitAsync(HangLimit);
    }

    [Fact]
    public async Task StopAsync_ShouldWaitForRunAsync_WhenCalledAsSoonAsRunAsyncBegins()
    {
        const int attempts = 20000; // whether the run was observable before it began used to depend on the timing of two threads
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var stopsThatDidNotWait = 0;

        for (var i = 0; i < attempts; i++)
        {
            var applicationLifetime = new FakeHostApplicationLifetime();
            IHostedService sut = null;
            sut = CreateSut(_ =>
            {
                if (sut.StopAsync(CancellationToken.None).IsCompleted) { stopsThatDidNotWait++; }
                return Task.CompletedTask;
            }, applicationLifetime, provider, new FakeHostLifetimeEvents(applicationLifetime));

            await sut.StartAsync(CancellationToken.None);
            applicationLifetime.NotifyStarted();
            await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit);
        }

        Assert.Equal(0, stopsThatDidNotWait);
    }

    [Fact]
    public async Task RunAsync_ShouldNotBeReportedAsFailure_WhenCanceledByTokenLinkedToShutdown()
    {
        var logger = new TestLogger<object>();
        await using var provider = CreateServiceProvider(logger);
        var applicationLifetime = new FakeHostApplicationLifetime();
        var running = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sut = CreateSut(async cancellationToken =>
        {
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            running.SetResult();
            await Task.Delay(Timeout.Infinite, deadline.Token); // the exception carries this token, not the one passed to RunAsync
        }, applicationLifetime, provider, new FakeHostLifetimeEvents(applicationLifetime));

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();
        await running.Task.WaitAsync(HangLimit);
        applicationLifetime.StopApplication();
        await sut.StopAsync(CancellationToken.None).WaitAsync(HangLimit);

        Assert.DoesNotContain(logger.Entries, entry => entry.LogLevel >= LogLevel.Warning);
    }

    [Fact]
    public async Task StopAsync_ShouldComplete_WhenShutdownIsNoLongerGraceful()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime);
        var uncooperative = new TaskCompletionSource();
        var sut = CreateSut(_ => uncooperative.Task, applicationLifetime, provider, events);
        using var shutdownTimeout = new CancellationTokenSource();

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();
        var stop = sut.StopAsync(shutdownTimeout.Token);
        await shutdownTimeout.CancelAsync();

        await stop.WaitAsync(HangLimit);
        uncooperative.SetResult();
    }

    [Fact]
    public async Task StopAsync_ShouldNotThrow_WhenApplicationWasNeverStarted()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var sut = CreateSut(_ => Task.CompletedTask, applicationLifetime, provider, new FakeHostLifetimeEvents(applicationLifetime));

        await sut.StartAsync(CancellationToken.None);
        await sut.StopAsync(CancellationToken.None).WaitAsync(HangLimit);
    }

    [Fact]
    public async Task StartAsync_ShouldStopApplicationWithoutRunning_WhenStartIsCanceled()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime);
        var runAsyncWasCalled = false;
        var sut = CreateSut(_ =>
        {
            runAsyncWasCalled = true;
            return Task.CompletedTask;
        }, applicationLifetime, provider, events);

        await sut.StartAsync(new CancellationToken(true));
        applicationLifetime.NotifyStarted();

        await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit);
        Assert.False(runAsyncWasCalled);
    }

    [Fact]
    public async Task StartAsync_ShouldStopApplicationWithoutRunning_WhenAssignedStartedCallbackThrows()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime) { OnApplicationStartedCallback = () => throw new InvalidOperationException("Simulated.") };
        var runAsyncWasCalled = false;
        var sut = CreateSut(_ =>
        {
            runAsyncWasCalled = true;
            return Task.CompletedTask;
        }, applicationLifetime, provider, events);

        await sut.StartAsync(CancellationToken.None);

        Assert.Throws<AggregateException>(applicationLifetime.NotifyStarted); // the host logs it
        Assert.True(applicationLifetime.StopApplicationWasCalled);
        Assert.False(runAsyncWasCalled);
    }

    [Fact]
    public async Task RunAsync_ShouldStopApplication_WhenExceptionEscapes()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime);
        var sut = CreateSut(_ => throw new NotImplementedException(), applicationLifetime, provider, events);

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();

        await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit);
        await sut.StopAsync(CancellationToken.None).WaitAsync(HangLimit);
    }

    [Fact]
    public async Task StopAsync_ShouldReportCompletion_WhenRunAsyncEndedAsShutdownTimeoutExpired()
    {
        var logger = new TestLogger<object>();
        await using var provider = CreateServiceProvider(logger);
        var applicationLifetime = new FakeHostApplicationLifetime();
        var sut = CreateSut(_ => Task.CompletedTask, applicationLifetime, provider, new FakeHostLifetimeEvents(applicationLifetime));

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();
        await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit);
        await sut.StopAsync(new CancellationToken(true));

        Assert.Equal(["RunAsync started.", "RunAsync completed successfully."], logger.Entries.Select(entry => entry.Message));
    }

    [Fact]
    public async Task StopAsync_ShouldReportAbandonment_AndLogLateException_WhenShutdownTimeoutExpires()
    {
        var logger = new TestLogger<object>();
        await using var provider = CreateServiceProvider(logger);
        var applicationLifetime = new FakeHostApplicationLifetime();
        var running = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var uncooperative = new TaskCompletionSource();
        var sut = CreateSut(_ =>
        {
            running.SetResult();
            return uncooperative.Task;
        }, applicationLifetime, provider, new FakeHostLifetimeEvents(applicationLifetime));

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();
        await running.Task.WaitAsync(HangLimit);
        await sut.StopAsync(new CancellationToken(true)).WaitAsync(HangLimit);

        Assert.Contains(logger.Entries, entry => entry.LogLevel == LogLevel.Warning && entry.Message.EndsWith("did not end within the time allowed for shutdown and was abandoned.", StringComparison.Ordinal));
        Assert.DoesNotContain(logger.Entries, entry => entry.Message == "RunAsync completed successfully.");

        uncooperative.SetException(new NotImplementedException());
        await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit); // requested once the run has ended

        Assert.Contains(logger.Entries, entry => entry.LogLevel == LogLevel.Critical);
    }

    [Fact]
    public async Task StopAsync_ShouldNotReportCompletion_WhenRunAsyncEndsAfterItWasAbandoned()
    {
        var logger = new TestLogger<object>();
        await using var provider = CreateServiceProvider(logger);
        var applicationLifetime = new FakeHostApplicationLifetime();
        var running = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var uncooperative = new TaskCompletionSource();
        var sut = CreateSut(_ =>
        {
            running.SetResult();
            return uncooperative.Task;
        }, applicationLifetime, provider, new FakeHostLifetimeEvents(applicationLifetime));

        await sut.StartAsync(CancellationToken.None);
        applicationLifetime.NotifyStarted();
        await running.Task.WaitAsync(HangLimit);
        await sut.StopAsync(new CancellationToken(true)).WaitAsync(HangLimit);
        uncooperative.SetResult();
        await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit);
        await sut.StopAsync(CancellationToken.None).WaitAsync(HangLimit); // an application that awaits IHost.StopAsync makes the host stop twice

        Assert.DoesNotContain(logger.Entries, entry => entry.Message == "RunAsync completed successfully.");
    }

    [Fact]
    public async Task StartAsync_ShouldInvokeStartedCallbackOnce_BeforeRunAsync_WhenCallbackIsReplaced()
    {
        await using var provider = HostedServiceTestFactory.CreateServiceProvider(services => services.AddLogging());
        var applicationLifetime = new FakeHostApplicationLifetime();
        var events = new FakeHostLifetimeEvents(applicationLifetime);
        var calls = new ConcurrentQueue<string>();
        var sut = CreateSut(_ =>
        {
            calls.Enqueue("RunAsync");
            return Task.CompletedTask;
        }, applicationLifetime, provider, events);

        await sut.StartAsync(CancellationToken.None);
        events.OnApplicationStartedCallback = () => calls.Enqueue("callback");
        applicationLifetime.NotifyStarted();
        await applicationLifetime.WaitForStopAsync().WaitAsync(HangLimit);

        Assert.Equal(["callback", "RunAsync"], calls);
    }

    private static ServiceProvider CreateServiceProvider(TestLogger<object> logger)
    {
        return HostedServiceTestFactory.CreateServiceProvider(services =>
        {
            services.AddSingleton(logger);
            services.AddSingleton(typeof(ILogger<>), typeof(ForwardingLogger<>)); // the category is private to each programming model
        });
    }

    private sealed class ForwardingLogger<T>(TestLogger<object> logger) : ILogger<T>
    {
        public IDisposable BeginScope<TState>(TState state) where TState : notnull => logger.BeginScope(state);

        public bool IsEnabled(LogLevel logLevel) => logger.IsEnabled(logLevel);

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) => logger.Log(logLevel, eventId, state, exception, formatter);
    }
}

public class ConsoleHostedServiceLifecycleTest : ConsoleLifecycleTest
{
    public ConsoleHostedServiceLifecycleTest(ITestOutputHelper output) : base(output)
    {
    }

    internal override IHostedService CreateSut(Func<CancellationToken, Task> runAsync, IHostApplicationLifetime applicationLifetime, IServiceProvider provider, IHostLifetimeEvents events)
    {
        return new ConsoleHostedService<FakeStartup>(new StaticStartupFactory<FakeStartup>(new FakeStartup(runAsync)), applicationLifetime, provider, events);
    }

    private sealed class FakeStartup(Func<CancellationToken, Task> runAsync) : ConsoleStartup(new ConfigurationBuilder().Build(), new FakeHostEnvironment())
    {
        public override void ConfigureServices(IServiceCollection services)
        {
        }

        public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken) => runAsync(cancellationToken);
    }
}

public class MinimalConsoleHostedServiceLifecycleTest : ConsoleLifecycleTest
{
    public MinimalConsoleHostedServiceLifecycleTest(ITestOutputHelper output) : base(output)
    {
    }

    internal override IHostedService CreateSut(Func<CancellationToken, Task> runAsync, IHostApplicationLifetime applicationLifetime, IServiceProvider provider, IHostLifetimeEvents events)
    {
        return new MinimalConsoleHostedService(new StaticProgramFactory(new FakeProgram(runAsync)), applicationLifetime, provider, events);
    }

    private sealed class FakeProgram(Func<CancellationToken, Task> runAsync) : MinimalConsoleProgram
    {
        public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken) => runAsync(cancellationToken);
    }
}
