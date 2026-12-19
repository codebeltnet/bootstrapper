---
uid: Codebelt.Bootstrapper.BootstrapperLogMessages
example:
- *content
---
The static `BootstrapperLogMessages` class centralizes the lifecycle log messages used by the console hosts: `RunAsyncStarted` when the run loop begins, `RunAsyncPrematureEnd` when the host stops before the run finishes, `RunAsyncCompleted` when the run finishes cleanly, `FatalErrorActivating` when the run loop's `catch` block sees an exception, and `UnableToActivateInstance` when the bootstrapper could not resolve a startup or program type. The following example builds a console logger through a `ServiceCollection`, wraps it with `Decorator.EncloseToExpose(logger, false)`, and exercises all five extensions across a clean run and a failed activation run: the clean path writes the started and completed messages, while the failure path writes the critical activation error, the missing-type warning, and the premature-end message.

> [!NOTE]
> The `BootstrapperLogMessages` class is not intended to be used directly. That is why it's hidden behind the `Decorator.EncloseToExpose(logger, false)` call. The extensions are intended to be used through the `IDecorator<ILogger>` interface and only internal to the `ConsoleHostedService<TStartup>` and `MinimalConsoleHostedService` classes.

```csharp
using System;
using Codebelt.Bootstrapper;
using Cuemon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BootstrapperLogMessagesDemo;

public class BootstrapperLogMessagesDemoHost
{
    public void Run()
    {
        using var services = new ServiceCollection()
            .AddLogging(builder => builder.AddConsole())
            .BuildServiceProvider();

        var logger = services.GetRequiredService<ILogger<BootstrapperLogMessagesDemoHost>>();
        var decorated = Decorator.EncloseToExpose(logger, false);

        Console.WriteLine("Clean run:");
        RunClean(decorated);
        Console.WriteLine("Failed activation run:");
        RunFailedActivation(decorated);
    }

    private static void RunClean(IDecorator<ILogger> decorated)
    {
        decorated.RunAsyncStarted();
        decorated.RunAsyncCompleted();
    }

    private static void RunFailedActivation(IDecorator<ILogger> decorated)
    {
        decorated.RunAsyncStarted();
        try
        {
            throw new InvalidOperationException("The startup type could not be activated.");
        }
        catch (Exception ex)
        {
            decorated.FatalErrorActivating(typeof(BootstrapperLogMessagesDemoHost).FullName!, ex);
        }
        decorated.UnableToActivateInstance(typeof(BootstrapperLogMessagesDemoHost).FullName!);
        decorated.RunAsyncPrematureEnd();
    }
}

public static class Program
{
    public static void Main() => new BootstrapperLogMessagesDemoHost().Run();
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="b3a50cb2cdb72756ce2314da"><a href="~/run-actions/b3a50cb2cdb72756ce2314da/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/b3a50cb2cdb72756ce2314da/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
