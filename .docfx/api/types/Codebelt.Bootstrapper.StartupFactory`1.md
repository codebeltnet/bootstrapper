---
uid: Codebelt.Bootstrapper.StartupFactory`1
example:
- *content
---
The following example shows how `StartupFactory<TStartup>` activates a `StartupRoot` partner from the host's `IServiceCollection`, configuration, and environment, then surfaces it through the `IStartupFactory<TStartup>.Instance` property. `UseBootstrapperStartup<MyStartup>` registers the factory during host build, which constructs `MyStartup`, runs `MyStartup.ConfigureServices` to register a marker service that reads the host configuration, and lets the example resolve `StartupFactory<MyStartup>` to read `Instance` and print the marker from the built service provider.

```csharp
using System;
using System.Collections.Generic;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace StartupFactoryDemo;

public class StartupMarker
{
    public StartupMarker(string message)
    {
        Message = message;
    }

    public string Message { get; }
}

public class MyStartup : StartupRoot
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public string Description => $"MyStartup activated for {Environment.EnvironmentName}.";

    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(new StartupMarker($"Configured feature '{Configuration["FeatureName"]}' through StartupFactory."));
    }
}

public static class Program
{
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseEnvironment(Environments.Development)
            .ConfigureAppConfiguration((context, builder) => builder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FeatureName"] = "Demo"
            }))
            .UseBootstrapperStartup<MyStartup>()
            .Build();

        var factory = (StartupFactory<MyStartup>)host.Services.GetRequiredService<IStartupFactory<MyStartup>>();
        var startup = factory.Instance;
        var marker = host.Services.GetRequiredService<StartupMarker>();

        Console.WriteLine(startup.Description);
        Console.WriteLine(marker.Message);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="e8b649131fdd9bda9456dc6a"><a href="~/run-actions/e8b649131fdd9bda9456dc6a/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/e8b649131fdd9bda9456dc6a/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
