using System;
using System.Linq;
using System.Threading.Tasks;
using Codebelt.Bootstrapper.Console.ExitCode.App;
using Microsoft.Extensions.Hosting;

namespace Codebelt.Bootstrapper.Console.ExplicitExitCode.App;

/// <summary>
/// Entry point that returns a value; the returned value takes precedence over <see cref="Environment.ExitCode"/>.
/// </summary>
public static class Program
{
    static async Task<int> Main(string[] args)
    {
        await ScenarioHost.Create(args).RunAsync(ScenarioHost.CallerToken);
        return args.Contains("--forward=true") ? Environment.ExitCode : 7;
    }
}
