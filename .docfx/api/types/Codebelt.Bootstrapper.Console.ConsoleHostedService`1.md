---
uid: Codebelt.Bootstrapper.Console.ConsoleHostedService`1
example:
- *content
---
The following example shows how `ConsoleHostedService<TStartup>` is registered by `UseConsoleStartup<TStartup>` on the conventional `IHostBuilder`. The example resolves the hosted service from the host and runs the host; `ConsoleHostedService<TStartup>` logs the run lifecycle through `BootstrapperLogMessages`, executes `MyStartup.RunAsync`, which writes a confirmation line, and then calls `IHostApplicationLifetime.StopApplication` to begin a graceful shutdown.

```csharp
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ConsoleHostedServiceDemo;

public class MyStartup : ConsoleStartup
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
    }

    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Console.WriteLine("MyStartup completed its console work.");
        return Task.CompletedTask;
    }
}

public static class Program
{
    public static async Task Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseBootstrapperLifetime()
            .UseBootstrapperStartup<MyStartup>()
            .UseConsoleStartup<MyStartup>()
            .Build();

        _ = host.Services.GetServices<IHostedService>().OfType<ConsoleHostedService<MyStartup>>().Single();
        await host.RunAsync();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="64ccf9c8a8a1466a82502519"><a href="~/run-actions/64ccf9c8a8a1466a82502519/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/64ccf9c8a8a1466a82502519/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
