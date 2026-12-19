---
uid: Codebelt.Bootstrapper.Web.WebProgram`1
example:
- *content
---
The following example shows how `WebProgram<TStartup>` is used as the base entry point for a conventional ASP.NET Core web application. The `CreateHostBuilder` helper composes `UseBootstrapperLifetime`, `UseBootstrapperEnvironmentDefaults<TStartup>`, and the built-in `ConfigureWebHostDefaults` so the resulting host wires `WebStartup` through the standard ASP.NET Core convention. The example derives a `Program : WebProgram<MyStartup>` so the protected `CreateHostBuilder` is reachable, resolves `IHostLifetimeEvents` to confirm the bootstrapper lifetime is registered, then runs the host so `MyStartup.ConfigurePipeline` answers requests with `Hello World!`.

```csharp
using System;
using Codebelt.Bootstrapper;
using Codebelt.Bootstrapper.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace WebProgramDemo;

public class MyStartup : WebStartup
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
    }

    public override void ConfigurePipeline(IApplicationBuilder app)
    {
        app.Run(async context => await context.Response.WriteAsync("Hello World!"));
    }
}

public class Program : WebProgram<MyStartup>
{
    public static void Main(string[] args)
    {
        using var host = CreateHostBuilder(args).Build();
        var events = host.Services.GetRequiredService<IHostLifetimeEvents>();
        events.OnApplicationStartedCallback = () => Console.WriteLine("Web application started.");
        host.Run();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="ab298c52fa22029186863b47"><a href="~/run-actions/ab298c52fa22029186863b47/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/ab298c52fa22029186863b47/docker.ps1" data-transport="docker">View Docker Script</a><p>Starts the host with a timeout, performs the demonstrated action, and shuts down cleanly.</p></div>
<!-- docfx-run-actions:end -->
