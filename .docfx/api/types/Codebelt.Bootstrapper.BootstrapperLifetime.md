---
uid: Codebelt.Bootstrapper.BootstrapperLifetime
example:
- *content
---
The following example shows how to install `BootstrapperLifetime` on a minimal host, resolve it from the service container as both `IHostLifetime` and `IHostLifetimeEvents`, and attach callbacks before starting and stopping the host. The `BootstrapperLifetime` replaces the default `Microsoft.Extensions.Hosting.Internal.ConsoleLifetime` so that consumers can subscribe to the same `IHostLifetimeEvents` surface area used by hosted services; the example prints started, stopping, and stopped confirmations and confirms both registrations return the same instance.

```csharp
using System;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BootstrapperLifetimeDemo;

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperLifetime();
        using var host = builder.Build();

        var lifetime = (BootstrapperLifetime)host.Services.GetRequiredService<IHostLifetime>();
        var events = host.Services.GetRequiredService<IHostLifetimeEvents>();
        Console.WriteLine($"IHostLifetimeEvents resolves to BootstrapperLifetime: {ReferenceEquals(lifetime, events)}");

        lifetime.OnApplicationStartedCallback = () => Console.WriteLine("Started.");
        lifetime.OnApplicationStoppingCallback = () => Console.WriteLine("Stopping.");
        lifetime.OnApplicationStoppedCallback = () => Console.WriteLine("Stopped.");

        host.Start();
        host.StopAsync().GetAwaiter().GetResult();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="f423c744aab2162a77d7e294"><a href="~/run-actions/f423c744aab2162a77d7e294/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/f423c744aab2162a77d7e294/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
