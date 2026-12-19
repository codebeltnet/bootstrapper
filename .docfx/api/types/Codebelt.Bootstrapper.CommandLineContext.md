---
uid: Codebelt.Bootstrapper.CommandLineContext
example:
- *content
---
The following example shows how to wrap the `args` array once at the start of `Main`, then pass the `CommandLineContext` to a helper that inspects `CommandLineContext.Args` for switches without passing the raw array around. Running the program with `--debug` prints `Debug bootstrap enabled.`; running it without that switch prints `Standard bootstrap enabled.`.

```csharp
using System;
using System.Linq;
using Codebelt.Bootstrapper;

namespace CommandLineContextDemo;

public static class Program
{
    public static void Main(string[] args)
    {
        var context = new CommandLineContext(args);
        Console.WriteLine(ResolveBootstrapMode(context));
    }

    private static string ResolveBootstrapMode(CommandLineContext context)
    {
        return context.Args.Contains("--debug", StringComparer.OrdinalIgnoreCase)
            ? "Debug bootstrap enabled."
            : "Standard bootstrap enabled.";
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="4195b6728a945b018c9f1c7d"><a href="~/run-actions/4195b6728a945b018c9f1c7d/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/4195b6728a945b018c9f1c7d/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
