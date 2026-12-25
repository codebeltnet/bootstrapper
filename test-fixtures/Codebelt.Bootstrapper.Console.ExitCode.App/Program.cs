using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Codebelt.Bootstrapper.Console.ExitCode.App;

/// <summary>
/// Entry point that does not return a value; the process exit code is whatever <see cref="System.Environment.ExitCode"/> holds.
/// </summary>
public static class Program
{
    static async Task Main(string[] args)
    {
        await ScenarioHost.Create(args).RunAsync(ScenarioHost.CallerToken);
        if (args.Contains("--embedded=true")) { await ContinueAsync(args); }
    }

    /// <summary>
    /// Simulates a process that embeds the host: it takes note of the outcome, resets the exit code and runs another host while the first run, abandoned by its host, fails.
    /// </summary>
    private static async Task ContinueAsync(string[] args)
    {
        System.Console.WriteLine($"embedder: {Environment.ExitCode}");
        Environment.ExitCode = 0;
        ScenarioApplication.AbandonedRun.SetResult();
        await ScenarioApplication.FatalErrorLogged.Task;
        await ScenarioHost.Create([.. args.Where(arg => !arg.StartsWith("--scenario=")), "--scenario=success"]).RunAsync();
    }
}
