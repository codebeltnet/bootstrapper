---
uid: Codebelt.Bootstrapper.Console.HostApplicationBuilderExtensions
example:
- *content
---
The following example shows how to compose `UseBootstrapperLifetime`, `UseBootstrapperProgram`, and `UseMinimalConsoleProgram` on a `HostApplicationBuilder` to wire a `MinimalConsoleProgram` implementation into the host. The `ProgramFactory` discovers the derived `MinimalConsoleProgram` in the entry assembly, and running the host lets `MinimalConsoleHostedService` execute its `RunAsync`, which writes a confirmation line before the host shuts down.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.Hosting;

namespace MinimalConsoleHostDemo;

public class MyProgram : MinimalConsoleProgram
{
    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Console.WriteLine("MyProgram completed its console work.");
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
        await host.RunAsync();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="098b40f6c9431452dc3dc634"><a href="~/run-actions/098b40f6c9431452dc3dc634/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/098b40f6c9431452dc3dc634/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.Console.HostApplicationBuilderExtensions.UseBootstrapperProgram
example:
- *content
---
The following example shows how to call `UseBootstrapperProgram` on a `HostApplicationBuilder` to register a `ProgramFactory`. The example resolves `IProgramFactory` from the built host and runs the activated `MinimalConsoleProgram` instance, which writes a confirmation line.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperProgramDemo;

public class MyProgram : MinimalConsoleProgram
{
    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Console.WriteLine("MyProgram was activated by the registered IProgramFactory.");
        return Task.CompletedTask;
    }
}

public static class Program
{
    public static async Task Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperProgram(typeof(MyProgram));

        using var host = builder.Build();
        var factory = host.Services.GetRequiredService<IProgramFactory>();
        await factory.Instance.RunAsync(host.Services, CancellationToken.None);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="4d0b8079cd6f0990647b90cf"><a href="~/run-actions/4d0b8079cd6f0990647b90cf/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/4d0b8079cd6f0990647b90cf/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.Console.HostApplicationBuilderExtensions.UseMinimalConsoleProgram
example:
- *content
---
The following example shows how to call `UseMinimalConsoleProgram` on a `HostApplicationBuilder` to register `MinimalConsoleHostedService` so the run loop is driven from a single hosted service. Running the host executes `MyProgram.RunAsync`, which writes a confirmation line, and then lets the hosted service stop the host.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.Hosting;

namespace UseMinimalConsoleProgramDemo;

public class MyProgram : MinimalConsoleProgram
{
    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Console.WriteLine("MinimalConsoleHostedService ran MyProgram.");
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
        await host.RunAsync();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="cba2ad9cc31292515603d1a0"><a href="~/run-actions/cba2ad9cc31292515603d1a0/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/cba2ad9cc31292515603d1a0/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
