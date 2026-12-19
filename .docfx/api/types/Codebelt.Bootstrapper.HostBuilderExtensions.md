---
uid: Codebelt.Bootstrapper.HostBuilderExtensions
example:
- *content
---
The following example shows how to install `BootstrapperLifetime`, register a conventional `StartupRoot` partner through `UseBootstrapperStartup<TStartup>`, and apply local-development environment defaults on a conventional `IHostBuilder` produced by `Host.CreateDefaultBuilder`.

```csharp
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HostBuilderExtensionsDemo;

public class MyStartup : StartupRoot
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
    }
}

public static class Program
{
    public static void Main()
    {
        var host = Host.CreateDefaultBuilder()
            .UseBootstrapperLifetime()
            .UseBootstrapperStartup<MyStartup>()
            .UseBootstrapperEnvironmentDefaults<MyStartup>()
            .Build();

        var lifetime = host.Services.GetRequiredService<IHostLifetime>();
        var factory = host.Services.GetRequiredService<IStartupFactory<MyStartup>>();
        host.Run();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="9f56a460589701963d6cac4e"><a href="~/run-actions/9f56a460589701963d6cac4e/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/9f56a460589701963d6cac4e/docker.ps1" data-transport="docker">View Docker Script</a><p>Starts the host with a timeout, performs the demonstrated action, and shuts down cleanly.</p></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostBuilderExtensions.UseBootstrapperLifetime
example:
- *content
---
The following example shows how to call `UseBootstrapperLifetime` on an `IHostBuilder` to install `BootstrapperLifetime` so the conventional host also exposes `IHostLifetimeEvents` to hosted services.

```csharp
using Codebelt.Bootstrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperLifetimeHostBuilderDemo;

public static class Program
{
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseBootstrapperLifetime()
            .Build();

        var lifetime = host.Services.GetRequiredService<IHostLifetime>();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="196a96a14a4b8929a0ffa4fa"><a href="~/run-actions/196a96a14a4b8929a0ffa4fa/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/196a96a14a4b8929a0ffa4fa/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostBuilderExtensions.UseBootstrapperStartup
example:
- *content
---
The following example shows how to call `UseBootstrapperStartup<TStartup>` on an `IHostBuilder` to register a `StartupRoot` partner. The `IStartupFactory<TStartup>` registered here produces the `TStartup` instance that consumers resolve from the service container.

```csharp
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperStartupDemo;

public class MyStartup : StartupRoot
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
    }
}

public static class Program
{
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseBootstrapperStartup<MyStartup>()
            .Build();

        var factory = host.Services.GetRequiredService<IStartupFactory<MyStartup>>();
        var startup = factory.Instance;
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="6708aea6129eae0499ce0cb0"><a href="~/run-actions/6708aea6129eae0499ce0cb0/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/6708aea6129eae0499ce0cb0/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostBuilderExtensions.UseBootstrapperEnvironmentDefaults
example:
- *content
---
The following example shows how to call `UseBootstrapperEnvironmentDefaults<TStartup>` on an `IHostBuilder` so that, when the environment is `LocalDevelopment`, user secrets for the `TStartup` type are added to the application's configuration. The first call sets the environment to `LocalDevelopment` so the addition is observable; the second call leaves the default `Development` environment to demonstrate the no-op path.

```csharp
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperEnvironmentDefaultsHostBuilderDemo;

public class MyStartup : StartupRoot
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
    }
}

public static class Program
{
    public static void Main()
    {
        using var localHost = Host.CreateDefaultBuilder()
            .UseEnvironment("LocalDevelopment")
            .UseBootstrapperEnvironmentDefaults<MyStartup>()
            .Build();

        using var defaultHost = Host.CreateDefaultBuilder()
            .UseEnvironment(Environments.Development)
            .UseBootstrapperEnvironmentDefaults<MyStartup>()
            .Build();

        localHost.Start();
        defaultHost.Start();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="9f27052f6753dfef2bcf26a3"><a href="~/run-actions/9f27052f6753dfef2bcf26a3/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/9f27052f6753dfef2bcf26a3/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
