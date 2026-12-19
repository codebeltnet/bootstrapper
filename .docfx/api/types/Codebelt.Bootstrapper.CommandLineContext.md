---
uid: Codebelt.Bootstrapper.CommandLineContext
example:
- *content
---
The following example shows how to wrap the `args` array once at the start of `Main`, then let the rest of the bootstrapper flow inspect `CommandLineContext.Args` for switches without passing the raw array around. The outcome changes when the `--debug` switch is present, so the captured arguments directly control the startup mode.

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

        var mode = context.Args.Contains("--debug", StringComparer.OrdinalIgnoreCase)
            ? "Debug bootstrap enabled."
            : "Standard bootstrap enabled.";

        Console.WriteLine(mode);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="23defa5a08992893a3d76a10"><a href="~/run-actions/23defa5a08992893a3d76a10/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/23defa5a08992893a3d76a10/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
