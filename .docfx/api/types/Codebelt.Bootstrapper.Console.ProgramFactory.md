---
uid: Codebelt.Bootstrapper.Console.ProgramFactory
example:
- *content
---
The following example shows how `ProgramFactory` activates a `MinimalConsoleProgram` from the entry assembly. Because `UseBootstrapperProgram` registers `ProgramFactory` as `IProgramFactory`, the example resolves that service as `ProgramFactory` and runs the activated program, which writes a confirmation line.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ProgramFactoryDemo;

public class MyProgram : MinimalConsoleProgram
{
    public override Task RunAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Console.WriteLine("ProgramFactory activated MyProgram.");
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
        var factory = (ProgramFactory)host.Services.GetRequiredService<IProgramFactory>();
        await factory.Instance.RunAsync(host.Services, CancellationToken.None);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="cb5b3676b9f029e3d7e49fac"><a href="~/run-actions/cb5b3676b9f029e3d7e49fac/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/cb5b3676b9f029e3d7e49fac/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
