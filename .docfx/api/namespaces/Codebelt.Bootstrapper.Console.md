---
uid: Codebelt.Bootstrapper.Console
summary: *content
---
The `Codebelt.Bootstrapper.Console` namespace delivers the console-specific implementation of the Codebelt bootstrapper, including `ConsoleProgram<TStartup>`/`ConsoleStartup` for the conventional Program/Startup pair and `MinimalConsoleProgram` for the minimal-host model.

Use it when the host is a console application — a long-running daemon, a cron-style job, or a CLI process — and you want the `BootstrapperLifetime` callbacks (`OnApplicationStartedCallback`, `OnApplicationStoppingCallback`, `OnApplicationStoppedCallback`) to surface in your `Startup` so you can log and tear down cleanly. The minimal variant reflects over the entry assembly to discover a concrete `MinimalConsoleProgram` type, so the project keeps a clean `Program.cs` while still hosting a real application model.

If you are starting a new console application, start with `MinimalConsoleProgram` and its `CreateHostBuilder` helper — it composes `UseBootstrapperLifetime`, `UseBootstrapperEnvironmentDefaults`, `UseBootstrapperProgram`, and `UseMinimalConsoleProgram` in one call. If you are keeping the conventional `Program.cs`/`Startup.cs` split, start with `ConsoleProgram<TStartup>` and pair it with `ConsoleStartup` to register services and override `RunAsync`.

[!INCLUDE [availability-modern](../../includes/availability-modern.md)]

### Exit codes

Both programming models report the outcome of the application through `Environment.ExitCode`, independently of logging and `SuppressStatusMessages`:

|Outcome|Process exit code|
|---|---|
|`RunAsync` completes|0, or the value the application assigned to `Environment.ExitCode`|
|An exception escapes `RunAsync`|1, or the nonzero value already assigned|
|The program or startup instance is missing, or a callback fails once the host has started|1, or the nonzero value already assigned|
|`RunAsync` is canceled because shutdown was requested|Unchanged; 0 unless the application assigned a value|
|`RunAsync` has not ended when `HostOptions.ShutdownTimeout` expires|1, or the nonzero value already assigned|
|`RunAsync` throws an `OperationCanceledException` without a shutdown request|1, or the nonzero value already assigned|
|Building or starting the host throws|The exception reaches the entry point; if unhandled, the runtime decides the nonzero value|

The token passed to `RunAsync` is canceled when shutdown is requested, for example by Ctrl+C, SIGTERM, `IHostApplicationLifetime.StopApplication` or the token given to the host. The host then waits for `RunAsync` to end, limited by `HostOptions.ShutdownTimeout` (30 seconds by default). When the timeout expires, the run is abandoned, a warning is logged and the outcome is reported as a failure, because nobody knows how it would have ended. An application that considers an interrupted run a failure can assign `Environment.ExitCode` itself.

Once shutdown has been requested, any `OperationCanceledException` that escapes `RunAsync` is regarded as cancellation, whichever token it originates from, because applications commonly wait on a token linked to the one they were given. To report an expired deadline of its own as a failure, an application can throw a `TimeoutException` instead.

`Environment.ExitCode` is shared by the entire process and is only used when the entry point returns `void` or `Task`. An entry point that returns `int` or `Task<int>` takes precedence, so return `Environment.ExitCode` after the host has run to forward the outcome. When embedding a host in a larger process, inspect or reset the value after the host has run.

### Requesting shutdown from within RunAsync

Call `IHostApplicationLifetime.StopApplication`, which only signals that shutdown is requested, and then let `RunAsync` end. Do not await `IHost.StopAsync` (or `IHost.WaitForShutdownAsync`) from within `RunAsync`: that call completes when the hosted services have stopped, the console hosted service stops when `RunAsync` has ended, and `RunAsync` would be waiting for the call. Neither side can yield until `HostOptions.ShutdownTimeout` expires, at which point the run is reported as a failure.

The following application stops itself after the third order. The host shuts down as soon as `RunAsync` returns, and the process exits with 0.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace RequestShutdownDemo;

public class Program : MinimalConsoleProgram<Program>
{
    static Task Main(string[] args)
    {
        return CreateHostBuilder(args).Build().RunAsync();
    }

    public override async Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var lifetime = serviceProvider.GetRequiredService<IHostApplicationLifetime>();
        var processed = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(100, CancellationToken.None);
            Console.WriteLine($"Processed order {++processed}.");
            if (processed == 3) { lifetime.StopApplication(); }
        }
    }
}
```

### Extension Members

|Type|Ext|Methods|
|--:|:-:|---|
|HostApplicationBuilder|⬇️|`UseBootstrapperProgram`, `UseMinimalConsoleProgram`|
|IHostBuilder|⬇️|`UseConsoleStartup<TStartup>`|
