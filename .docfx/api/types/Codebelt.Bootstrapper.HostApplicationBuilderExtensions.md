---
uid: Codebelt.Bootstrapper.HostApplicationBuilderExtensions
example:
- *content
---
The following example sets the minimal-host environment to `LocalDevelopment` on a `HostApplicationBuilder`, calls `UseBootstrapperLifetime` and `UseBootstrapperEnvironmentDefaults`, and confirms the observable effects: the host resolves `IHostLifetime` as `BootstrapperLifetime`, and the configuration builder gains a user-secrets source for the application assembly (the run-action project supplies a user-secrets ID; a regular project sets `<UserSecretsId>` in its project file).

```csharp
using System;
using System.IO;
using System.Linq;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HostApplicationBuilderExtensionsDemo;

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            EnvironmentName = "LocalDevelopment"
        });

        var secretsBefore = builder.Configuration.Sources.OfType<FileConfigurationSource>().Count(IsUserSecretsSource);
        builder.UseBootstrapperLifetime();
        builder.UseBootstrapperEnvironmentDefaults();
        var secretsAfter = builder.Configuration.Sources.OfType<FileConfigurationSource>().Count(IsUserSecretsSource);

        using var host = builder.Build();
        var lifetime = host.Services.GetRequiredService<IHostLifetime>();

        Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
        Console.WriteLine($"BootstrapperLifetime installed: {lifetime is BootstrapperLifetime}");
        Console.WriteLine($"User secrets source added: {secretsAfter == secretsBefore + 1}");
    }

    private static bool IsUserSecretsSource(FileConfigurationSource source)
    {
        return source.Path is not null && string.Equals(Path.GetFileName(source.Path), "secrets.json", StringComparison.OrdinalIgnoreCase);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="221e0174b35b95557fa421ba"><a href="~/run-actions/221e0174b35b95557fa421ba/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/221e0174b35b95557fa421ba/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostApplicationBuilderExtensions.UseBootstrapperLifetime
example:
- *content
---
The following example calls `UseBootstrapperLifetime` on a `HostApplicationBuilder` to replace the default `IHostLifetime` with `BootstrapperLifetime`, resolves `IHostLifetimeEvents` to attach startup, stopping, and stopped callbacks, and starts and stops the host so each callback writes its confirmation line.

```csharp
using System;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperLifetimeDemo;

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperLifetime();
        using var host = builder.Build();

        var lifetime = host.Services.GetRequiredService<IHostLifetime>();
        var events = host.Services.GetRequiredService<IHostLifetimeEvents>();
        events.OnApplicationStartedCallback = () => Console.WriteLine("Started callback invoked.");
        events.OnApplicationStoppingCallback = () => Console.WriteLine("Stopping callback invoked.");
        events.OnApplicationStoppedCallback = () => Console.WriteLine("Stopped callback invoked.");

        Console.WriteLine($"BootstrapperLifetime installed: {lifetime is BootstrapperLifetime}");
        host.Start();
        host.StopAsync().GetAwaiter().GetResult();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="659181f615c99fc6c3ec128f"><a href="~/run-actions/659181f615c99fc6c3ec128f/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/659181f615c99fc6c3ec128f/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostApplicationBuilderExtensions.UseBootstrapperEnvironmentDefaults
example:
- *content
---
The following example sets the `HostApplicationBuilder` environment to `LocalDevelopment`, calls `UseBootstrapperEnvironmentDefaults`, and confirms that the call returns the same builder and adds a user-secrets configuration source for the application assembly resolved from `IHostEnvironment.ApplicationName` (the run-action project supplies a user-secrets ID; a regular project sets `<UserSecretsId>` in its project file).

```csharp
using System;
using System.IO;
using System.Linq;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperEnvironmentDefaultsDemo;

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            EnvironmentName = "LocalDevelopment"
        });

        var secretsBefore = builder.Configuration.Sources.OfType<FileConfigurationSource>().Count(IsUserSecretsSource);
        var result = builder.UseBootstrapperEnvironmentDefaults();
        var secretsAfter = builder.Configuration.Sources.OfType<FileConfigurationSource>().Count(IsUserSecretsSource);

        Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
        Console.WriteLine($"Builder returned unchanged: {ReferenceEquals(builder, result)}");
        Console.WriteLine($"User secrets source added: {secretsAfter == secretsBefore + 1}");
    }

    private static bool IsUserSecretsSource(FileConfigurationSource source)
    {
        return source.Path is not null && string.Equals(Path.GetFileName(source.Path), "secrets.json", StringComparison.OrdinalIgnoreCase);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="893513b818d4679e0736b56e"><a href="~/run-actions/893513b818d4679e0736b56e/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/893513b818d4679e0736b56e/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
