---
uid: Codebelt.Bootstrapper.Console.MinimalConsoleHostedService
example:
- *content
---
The following example shows how `MinimalConsoleHostedService` is registered by `UseMinimalConsoleProgram` on a `HostApplicationBuilder`. When the host runs, the service subscribes to `IHostLifetimeEvents.OnApplicationStartedCallback`, runs `MyProgram.RunAsync`, and then calls `IHostApplicationLifetime.StopApplication` to begin a graceful shutdown. The example resolves the hosted service from the host before starting it, and `MyProgram.RunAsync` writes a confirmation line.

```csharp
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MinimalConsoleHostedServiceDemo;

public class MyProgram : MinimalConsoleProgram
{
    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Console.WriteLine("MinimalConsoleHostedService executed MyProgram.");
        return Task.CompletedTask;
    }
}

public static class Program
{
    public static async Task Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperLifetime();
        builder.UseBootstrapperProgram(typeof(MyProgram));
        builder.UseMinimalConsoleProgram();

        using var host = builder.Build();
        _ = host.Services.GetServices<IHostedService>().OfType<MinimalConsoleHostedService>().Single();
        await host.RunAsync();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="1e361e9e695c5996049a0f5f"><a href="~/run-actions/1e361e9e695c5996049a0f5f/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/1e361e9e695c5996049a0f5f/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
