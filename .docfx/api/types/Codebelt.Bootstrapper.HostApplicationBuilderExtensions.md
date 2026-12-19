---
uid: Codebelt.Bootstrapper.HostApplicationBuilderExtensions
example:
- *content
---
The following example shows how to install `BootstrapperLifetime` and apply local-development environment defaults on a minimal-host `HostApplicationBuilder` so that user secrets from the application assembly are added to configuration when the environment is `LocalDevelopment`.

```csharp
using Codebelt.Bootstrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HostApplicationBuilderExtensionsDemo;

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperLifetime();
        builder.UseBootstrapperEnvironmentDefaults();

        var host = builder.Build();
        host.Start();

        var lifetime = host.Services.GetRequiredService<IHostLifetime>();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="0ff20519a27324a0b8624f7e"><a href="~/run-actions/0ff20519a27324a0b8624f7e/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/0ff20519a27324a0b8624f7e/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostApplicationBuilderExtensions.UseBootstrapperLifetime
example:
- *content
---
The following example shows how to call `UseBootstrapperLifetime` on a `HostApplicationBuilder` to replace the default `IHostLifetime` with `BootstrapperLifetime`, exposing `IHostLifetimeEvents` so hosted services can subscribe to startup and shutdown callbacks.

```csharp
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

        var host = builder.Build();
        var lifetime = host.Services.GetRequiredService<IHostLifetime>();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="45870c7e90aa3513482b41b2"><a href="~/run-actions/45870c7e90aa3513482b41b2/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/45870c7e90aa3513482b41b2/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostApplicationBuilderExtensions.UseBootstrapperEnvironmentDefaults
example:
- *content
---
The following example shows how to call `UseBootstrapperEnvironmentDefaults` on a `HostApplicationBuilder` so that, when the environment is `LocalDevelopment`, the application assembly is resolved from `IHostEnvironment.ApplicationName` and user secrets are added to the configuration builder.

```csharp
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperEnvironmentDefaultsDemo;

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperEnvironmentDefaults();

        var host = builder.Build();
        host.Start();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="4851250ff6630974ad0a20d1"><a href="~/run-actions/4851250ff6630974ad0a20d1/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/4851250ff6630974ad0a20d1/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
