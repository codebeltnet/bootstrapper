using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Codebelt.Bootstrapper.Console.Assets;

/// <summary>
/// Runs an already built application in a process of its own, so that its exit code is the one reported by the operating system and never that of the test runner.
/// </summary>
public static class ChildProcess
{
    private static readonly TimeSpan HangLimit = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Runs the specified application to completion; fails the test when the process does not exit by itself within the limit.
    /// </summary>
    /// <param name="projectName">The name of the project in the <c>test-fixtures</c> folder; built together with the test project.</param>
    /// <param name="arguments">The arguments of the application.</param>
    /// <param name="terminateOnOutput">When specified, SIGTERM is sent to the process once this line is written.</param>
    public static async Task<ChildProcessResult> RunAsync(string projectName, string[] arguments, string terminateOnOutput = null)
    {
        var applicationDirectory = GetApplicationDirectory(projectName);
        var startInfo = new ProcessStartInfo(GetDotnetPath())
        {
            WorkingDirectory = applicationDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add(Path.Combine(applicationDirectory, $"{projectName}.dll"));
        foreach (var argument in arguments) { startInfo.ArgumentList.Add(argument); }

        using var process = Process.Start(startInfo)!;
        var standardError = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        var standardOutput = ReadOutputAsync(process, terminateOnOutput);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        limit.CancelAfter(HangLimit);

        try
        {
            await process.WaitForExitAsync(limit.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(true);
            Assert.Fail($"The process did not exit within {HangLimit}.{Environment.NewLine}{await standardOutput}");
        }

        return new ChildProcessResult(process.ExitCode, await standardOutput, await standardError);
    }

    private static async Task<string> ReadOutputAsync(Process process, string terminateOnOutput)
    {
        var output = new StringBuilder();
        while (await process.StandardOutput.ReadLineAsync() is { } line)
        {
            output.AppendLine(line);
            if (terminateOnOutput != null && line == terminateOnOutput)
            {
                using var kill = Process.Start("kill", ["-TERM", process.Id.ToString()]);
                await kill.WaitForExitAsync();
            }
        }
        return output.ToString();
    }

    private static string GetApplicationDirectory(string projectName)
    {
        // test/<project>/bin/<configuration>/<framework>/ maps to test-fixtures/<projectName>/bin/<configuration>/<framework>/.
        var testProjectDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        var outputPath = Path.GetRelativePath(testProjectDirectory, AppContext.BaseDirectory);
        return Path.GetFullPath(Path.Combine(testProjectDirectory, "..", "..", "test-fixtures", projectName, outputPath));
    }

    private static string GetDotnetPath()
    {
        // <root>/shared/Microsoft.NETCore.App/<version>/ of the runtime that executes the tests.
        var root = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
        return Path.Combine(root, OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");
    }
}

/// <summary>
/// Represents the outcome of a process that has exited.
/// </summary>
public sealed record ChildProcessResult(int ExitCode, string StandardOutput, string StandardError);
