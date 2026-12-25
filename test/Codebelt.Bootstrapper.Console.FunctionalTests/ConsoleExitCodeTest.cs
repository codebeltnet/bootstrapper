using System;
using System.Linq;
using System.Threading.Tasks;
using Codebelt.Bootstrapper.Console.Assets;
using Codebelt.Extensions.Xunit;
using Xunit;

namespace Codebelt.Bootstrapper.Console;

/// <summary>
/// Verifies the exit code reported by the operating system for the behavior shared by both console programming models.
/// </summary>
public abstract class ConsoleExitCodeTest : Test
{
    private const string ShortShutdownTimeout = "--shutdown-timeout=00:00:00.250";

    private readonly string _model;

    protected ConsoleExitCodeTest(string model, ITestOutputHelper output) : base(output)
    {
        _model = model;
    }

    [Fact]
    public async Task Process_ShouldExitWithZero_WhenRunAsyncCompletes()
    {
        var result = await RunAsync("success");

        Assert.Equal(0, result.ExitCode);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldPreserveExitCode_WhenRunAsyncCompletesWithConsumerDefinedExitCode()
    {
        var result = await RunAsync("success-with-exit-code");

        Assert.Equal(42, result.ExitCode);
    }

    [Theory]
    [InlineData("throw-synchronously")]
    [InlineData("throw-asynchronously")]
    public async Task Process_ShouldExitWithOne_WhenExceptionEscapesRunAsync(string scenario)
    {
        var result = await RunAsync(scenario);

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Fatal error occurred while activating", result.StandardOutput);
        Assert.Contains(nameof(NotImplementedException), result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenExceptionEscapesRunAsyncAndLoggingIsSuppressed()
    {
        var result = await RunAsync("throw-asynchronously", "--quiet=true");

        Assert.Equal(1, result.ExitCode);
        Assert.DoesNotContain("Fatal error", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldPreserveExitCode_WhenExceptionEscapesRunAsyncAfterConsumerDefinedExitCode()
    {
        var result = await RunAsync("throw-with-exit-code");

        Assert.Equal(42, result.ExitCode);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenExceptionEscapesRunAsyncAfterShutdownWasRequested()
    {
        var result = await RunAsync("throw-after-shutdown-request");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Fatal error occurred while activating", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenOperationCanceledExceptionIsUnrelatedToShutdown()
    {
        var result = await RunAsync("throw-unrelated-cancellation");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Fatal error occurred while activating", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Theory]
    [InlineData("cancel-by-shutdown-request", 0)]
    [InlineData("cancel-by-caller", 0)]
    [InlineData("cancel-with-exit-code", 42)]
    public async Task Process_ShouldNotReportFailure_WhenRunAsyncIsCanceledByShutdown(string scenario, int expectedExitCode)
    {
        var result = await RunAsync(scenario);

        Assert.Equal(expectedExitCode, result.ExitCode);
        Assert.Contains("application: canceled", result.StandardOutput);
        Assert.DoesNotContain("Fatal error", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithZero_WhenRunAsyncIsCanceledByTerminationSignal()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "SIGTERM cannot be sent to another process on Windows.");

        var result = await RunAsync("cancel-by-signal", terminateOnOutput: "application: awaiting signal");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("application: canceled", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitPromptly_WhenRunAsyncRequestsShutdownAndCompletes()
    {
        var result = await RunAsync("complete-after-shutdown-request"); // the shutdown timeout far exceeds the limit imposed on the process

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("RunAsync completed successfully.", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Theory]
    [InlineData("ignore-shutdown-request", 1)]
    [InlineData("ignore-shutdown-request-with-exit-code", 42)]
    [InlineData("await-host-stop", 1)]
    public async Task Process_ShouldReportFailure_WhenRunAsyncIsAbandonedAtShutdownTimeout(string scenario, int expectedExitCode)
    {
        var result = await RunAsync(scenario, ShortShutdownTimeout);

        Assert.Equal(expectedExitCode, result.ExitCode);
        Assert.Contains("did not end within the time allowed for shutdown and was abandoned.", result.StandardOutput);
        Assert.DoesNotContain("RunAsync completed successfully.", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldNotBeAffectedByAbandonedRun_WhenAnotherHostSucceeds()
    {
        var result = await RunAsync("Codebelt.Bootstrapper.Console.ExitCode.App", "throw-after-abandonment", [ShortShutdownTimeout, "--embedded=true"]);

        Assert.Contains("embedder: 1", result.StandardOutput);
        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.StandardError);
    }

    [Theory]
    [InlineData("stop-while-starting")]
    [InlineData("stop-in-started-callback")]
    public async Task Process_ShouldExitWithZeroWithoutRunning_WhenShutdownIsRequestedBeforeRunAsync(string scenario)
    {
        var result = await RunAsync(scenario);

        Assert.Equal(0, result.ExitCode);
        Assert.DoesNotContain("application: running", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Theory]
    [InlineData("started-callback-replaced", "callback: started")]
    [InlineData("started-callback-replaced-late", "callback: started")]
    [InlineData("started-callback-removed")]
    public async Task Process_ShouldRunApplication_WhenApplicationStartedCallbackIsReplaced(string scenario, params string[] expectedCallbacks)
    {
        var result = await RunAsync(scenario);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedCallbacks, result.StandardOutput.Split(Environment.NewLine).Where(line => line.StartsWith("callback: ", StringComparison.Ordinal)));
        Assert.Contains("application: running", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenFactoryReturnsNull()
    {
        var result = await RunAsync("null-instance");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Unable to activate an instance of", result.StandardOutput);
        Assert.DoesNotContain("application: running", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenApplicationStartedCallbackThrows()
    {
        var result = await RunAsync("started-callback-throws");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Simulated failure in started callback.", result.StandardOutput);
        Assert.DoesNotContain("application: running", result.StandardOutput);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenLoggingTheFatalErrorThrows()
    {
        var result = await RunAsync("logger-throws");

        Assert.Equal(1, result.ExitCode);
        AssertGracefulShutdown(result);
    }

    [Fact]
    public async Task Process_ShouldExitWithNonZero_WhenConstructorThrows()
    {
        var result = await RunAsync("constructor-throws");

        AssertUnhandledException(result, "Simulated failure in constructor.");
    }

    [Theory]
    [InlineData("--forward=true", 1)]
    [InlineData("--forward=false", 7)]
    public async Task Process_ShouldExitWithReturnedValue_WhenEntryPointReturnsExitCode(string forward, int expectedExitCode)
    {
        var result = await RunAsync("Codebelt.Bootstrapper.Console.ExplicitExitCode.App", "throw-asynchronously", [forward]);

        Assert.Equal(expectedExitCode, result.ExitCode);
        AssertGracefulShutdown(result);
    }

    protected Task<ChildProcessResult> RunAsync(string scenario, string argument = null, string terminateOnOutput = null)
    {
        return RunAsync("Codebelt.Bootstrapper.Console.ExitCode.App", scenario, argument == null ? [] : [argument], terminateOnOutput);
    }

    private async Task<ChildProcessResult> RunAsync(string assemblyName, string scenario, string[] arguments, string terminateOnOutput = null)
    {
        var result = await ChildProcess.RunAsync(assemblyName, [$"--model={_model}", $"--scenario={scenario}", .. arguments], terminateOnOutput);
        TestOutput.WriteLine($"Exit code: {result.ExitCode}{Environment.NewLine}{result.StandardOutput}{result.StandardError}");
        return result;
    }

    protected static void AssertGracefulShutdown(ChildProcessResult result)
    {
        var lines = result.StandardOutput.Split(Environment.NewLine).Where(line => line.StartsWith("lifetime: ", StringComparison.Ordinal) || line.StartsWith("resource: ", StringComparison.Ordinal));
        Assert.Equal(["lifetime: stopping", "lifetime: stopped", "resource: disposed"], lines);
        Assert.Empty(result.StandardError);
    }

    protected static void AssertUnhandledException(ChildProcessResult result, string message)
    {
        // The runtime decides the exit code of an unhandled exception, and it differs between Windows and Linux.
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(message, result.StandardError);
        Assert.DoesNotContain("application: running", result.StandardOutput);
    }
}
