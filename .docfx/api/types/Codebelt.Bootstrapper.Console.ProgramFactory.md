---
uid: Codebelt.Bootstrapper.Console.ProgramFactory
example:
- *content
---
The following example shows how `ProgramFactory` activates a derived `MinimalConsoleProgram` from the entry assembly. The factory is what `UseBootstrapperProgram` registers, so consumer code resolves `IProgramFactory.Instance` (and can cast the registered service to `ProgramFactory` to confirm the concrete type).

```csharp
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ProgramFactoryDemo;

public class MyProgram : MinimalConsoleProgram
{
    public override Task RunAsync(System.IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public static class Program
{
    public static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.UseBootstrapperProgram(typeof(MyProgram));

        using var host = builder.Build();
        var factory = (ProgramFactory)host.Services.GetRequiredService<IProgramFactory>();
        var program = factory.Instance;
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="77b4d47a500b362c8b0cedaa"><a href="~/run-actions/77b4d47a500b362c8b0cedaa/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/77b4d47a500b362c8b0cedaa/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
