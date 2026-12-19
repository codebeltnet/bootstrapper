---
uid: Codebelt.Bootstrapper.Console.HostBuilderExtensions
example:
- *content
---
The following example shows how to call `UseConsoleStartup<TStartup>` on a conventional `IHostBuilder` to register a `ConsoleHostedService<TStartup>` so the host runs the startup's `RunAsync` method from a hosted service. The startup writes a confirmation line when its work executes, and the host shuts down after the run completes.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseConsoleStartupDemo;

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
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseBootstrapperLifetime()
            .UseBootstrapperStartup<MyStartup>()
            .UseConsoleStartup<MyStartup>()
            .Build();

        host.Run();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="5d8f9580af0b06be2676946f"><a href="~/run-actions/5d8f9580af0b06be2676946f/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/5d8f9580af0b06be2676946f/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.Console.HostBuilderExtensions.UseConsoleStartup
example:
- *content
---
The following example shows how to call `UseConsoleStartup<TStartup>` on a conventional `IHostBuilder` to register the console-style hosted service that drives `TStartup.RunAsync` from inside the host. The startup writes a confirmation line when its work executes, and the host shuts down after the run completes.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseConsoleStartupGenericDemo;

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
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseBootstrapperLifetime()
            .UseBootstrapperStartup<MyStartup>()
            .UseConsoleStartup<MyStartup>()
            .Build();

        host.Run();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="871cd3683f0f04c97dd3146c"><a href="~/run-actions/871cd3683f0f04c97dd3146c/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/871cd3683f0f04c97dd3146c/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
