---
uid: Codebelt.Bootstrapper.HostBuilderExtensions
example:
- *content
---
The following example configures a conventional `IHostBuilder` produced by `Host.CreateDefaultBuilder`: it sets the `LocalDevelopment` environment, installs `BootstrapperLifetime`, registers the `StartupRoot` partner through `UseBootstrapperStartup<MyStartup>`, and applies `UseBootstrapperEnvironmentDefaults<MyStartup>`. The example declares a `UserSecretsId` assembly attribute so the single-file host project has the same user-secrets identity that a regular project configures with `<UserSecretsId>` in its project file. `MyStartup.ConfigureServices` registers a hosted service that subscribes to `IHostLifetimeEvents` and, once the host starts, prints confirmation of the installed lifetime, the startup factory, and the user-secrets configuration source before the host runs until shutdown.

```csharp
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// A project normally sets <UserSecretsId> in its .csproj; this assembly attribute makes the single-file sample equivalent.
[assembly: UserSecretsId("HostBuilderExtensionsDemo")]

namespace HostBuilderExtensionsDemo;

public class MyStartup : StartupRoot
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddHostedService<StartupConfirmationService>();
    }
}

public class StartupConfirmationService : IHostedService
{
    private readonly IHostLifetime _lifetime;
    private readonly IStartupFactory<MyStartup> _factory;
    private readonly IConfiguration _configuration;
    private readonly IHostLifetimeEvents _events;

    public StartupConfirmationService(IHostLifetime lifetime, IStartupFactory<MyStartup> factory, IConfiguration configuration, IHostLifetimeEvents events)
    {
        _lifetime = lifetime;
        _factory = factory;
        _configuration = configuration;
        _events = events;
        _events.OnApplicationStartedCallback = () =>
        {
            var userSecretsConfigured = ((IConfigurationRoot)_configuration).Providers
                .OfType<FileConfigurationProvider>()
                .Any(provider => provider.Source.Path is not null && provider.Source.Path.EndsWith("secrets.json", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"BootstrapperLifetime installed: {_lifetime is BootstrapperLifetime}");
            Console.WriteLine($"Startup factory available: {_factory.Instance is not null}");
            Console.WriteLine($"User secrets configured: {userSecretsConfigured}");
            Console.WriteLine("Host started.");
        };
        _events.OnApplicationStoppingCallback = () => Console.WriteLine("Host stopping.");
        _events.OnApplicationStoppedCallback = () => Console.WriteLine("Host stopped.");
    }

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

public static class Program
{
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseEnvironment("LocalDevelopment")
            .UseBootstrapperLifetime()
            .UseBootstrapperStartup<MyStartup>()
            .UseBootstrapperEnvironmentDefaults<MyStartup>()
            .Build();

        host.Run();
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="93f417d79b8e8b2854eb6d90"><a href="~/run-actions/93f417d79b8e8b2854eb6d90/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/93f417d79b8e8b2854eb6d90/docker.ps1" data-transport="docker">View Docker Script</a><p>Starts the host with a timeout, performs the demonstrated action, and shuts down cleanly.</p></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostBuilderExtensions.UseBootstrapperLifetime
example:
- *content
---
The following example calls `UseBootstrapperLifetime` on a conventional `IHostBuilder`, resolves `IHostLifetime` and `IHostLifetimeEvents`, attaches startup, stopping, and stopped callbacks, and starts and stops the host so each callback writes its confirmation line.

```csharp
using System;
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
<div class="docfx-run-actions" data-example-id="3c619e7c57bf5d7155ca4ca5"><a href="~/run-actions/3c619e7c57bf5d7155ca4ca5/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/3c619e7c57bf5d7155ca4ca5/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostBuilderExtensions.UseBootstrapperStartup
example:
- *content
---
The following example calls `UseBootstrapperStartup<MyStartup>` on an `IHostBuilder` to register a `StartupRoot` partner and its `IStartupFactory<MyStartup>`. Building the host constructs `MyStartup` with the host configuration and environment, runs `MyStartup.ConfigureServices` to register a marker service, and the example resolves `IStartupFactory<MyStartup>` for the created startup instance and reads the marker from the built service provider.

```csharp
using System;
using Codebelt.Bootstrapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace UseBootstrapperStartupDemo;

public class StartupMarker
{
    public StartupMarker(string message)
    {
        Message = message;
    }

    public string Message { get; }
}

public class MyStartup : StartupRoot
{
    public MyStartup(IConfiguration configuration, IHostEnvironment environment) : base(configuration, environment)
    {
    }

    public string Description => $"MyStartup created for {Environment.EnvironmentName}.";

    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(new StartupMarker("MyStartup.ConfigureServices registered this marker."));
    }
}

public static class Program
{
    public static void Main()
    {
        using var host = Host.CreateDefaultBuilder()
            .UseEnvironment(Environments.Development)
            .UseBootstrapperStartup<MyStartup>()
            .Build();

        var factory = host.Services.GetRequiredService<IStartupFactory<MyStartup>>();
        var startup = factory.Instance;
        var marker = host.Services.GetRequiredService<StartupMarker>();

        Console.WriteLine(startup.Description);
        Console.WriteLine(marker.Message);
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="0ca67ea06a6d1b51e7c5496c"><a href="~/run-actions/0ca67ea06a6d1b51e7c5496c/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/0ca67ea06a6d1b51e7c5496c/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->

---
uid: Codebelt.Bootstrapper.HostBuilderExtensions.UseBootstrapperEnvironmentDefaults
example:
- *content
---
The following example calls `UseBootstrapperEnvironmentDefaults<TStartup>` on a conventional `IHostBuilder` twice: once with the `LocalDevelopment` environment and once with the explicit `Production` environment, then inspects each built host's `IConfiguration` providers. The `LocalDevelopment` host gains a user-secrets provider for the `MyStartup` assembly, while the `Production` host keeps no user-secrets provider because the call is a no-op outside local development (the run-action project supplies a user-secrets ID; a regular project sets `<UserSecretsId>` in its project file).

```csharp
using System;
using System.IO;
using System.Linq;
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

        using var productionHost = Host.CreateDefaultBuilder()
            .UseEnvironment(Environments.Production)
            .UseBootstrapperEnvironmentDefaults<MyStartup>()
            .Build();

        Console.WriteLine($"LocalDevelopment user secrets configured: {HasUserSecretsProvider(localHost)}");
        Console.WriteLine($"Production user secrets configured: {HasUserSecretsProvider(productionHost)}");
    }

    private static bool HasUserSecretsProvider(IHost host)
    {
        var configuration = (IConfigurationRoot)host.Services.GetRequiredService<IConfiguration>();
        return configuration.Providers
            .OfType<FileConfigurationProvider>()
            .Any(provider => provider.Source.Path is not null && string.Equals(Path.GetFileName(provider.Source.Path), "secrets.json", StringComparison.OrdinalIgnoreCase));
    }
}
```

<!-- docfx-run-actions:start -->
<div class="docfx-run-actions" data-example-id="8254fa17df4bb0c03173ed0f"><a href="~/run-actions/8254fa17df4bb0c03173ed0f/native.ps1" data-transport="native">View Native Script</a> · <a href="~/run-actions/8254fa17df4bb0c03173ed0f/docker.ps1" data-transport="docker">View Docker Script</a></div>
<!-- docfx-run-actions:end -->
