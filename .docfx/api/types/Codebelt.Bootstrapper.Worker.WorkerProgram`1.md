---
uid: Codebelt.Bootstrapper.Worker.WorkerProgram`1
example:
- *content
---
The following example shows how `WorkerProgram<TStartup>` is used as the base entry point for a conventional .NET worker service. The `CreateHostBuilder` helper composes `UseBootstrapperLifetime`, `UseBootstrapperEnvironmentDefaults<TStartup>`, and `UseBootstrapperStartup<TStartup>` so the resulting host wires the `WorkerStartup` partner through the standard bootstrapper convention. The example derives a `Program : WorkerProgram<MyStartup>` so the protected `CreateHostBuilder` is reachable, resolves `IStartupFactory<MyStartup>` and `IHostLifetimeEvents` to confirm the bootstrapper registrations, and registers `MyWorker` in `MyStartup.ConfigureServices`; running the host starts the worker and exposes the lifetime callbacks that write worker start, stopping, and stopped messages.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace WorkerProgramDemo;

public class MyStartup : WorkerStartup
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddHostedService<MyWorker>();
    }
}

public class MyWorker : BackgroundService
{
    private readonly IHostLifetimeEvents _events;

    public MyWorker(IHostLifetimeEvents events)
    {
        _events = events;
        _events.OnApplicationStartedCallback = () => Console.WriteLine("Worker started.");
        _events.OnApplicationStoppingCallback = () => Console.WriteLine("Worker stopping.");
        _events.OnApplicationStoppedCallback = () => Console.WriteLine("Worker stopped.");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Expected when the host shuts down.
        }
    }
}

public class Program : WorkerProgram<MyStartup>
{
    public static void Main(string[] args)
    {
        using var host = CreateHostBuilder(args).Build();
        _ = host.Services.GetRequiredService<IStartupFactory<MyStartup>>();
        _ = host.Services.GetRequiredService<IHostLifetimeEvents>();
        host.Run();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="537010a1c40125f3c32bd0a2"><a href="~/run-actions/537010a1c40125f3c32bd0a2/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/537010a1c40125f3c32bd0a2/docker.ps1" data-transport="docker">View Docker Script</a><p>Starts the host with a timeout, performs the demonstrated action, and shuts down cleanly.</p></div>
<!-- docfx-run-actions:end -->
