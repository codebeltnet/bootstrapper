using System.Threading.Tasks;
using Xunit;

namespace Codebelt.Bootstrapper.Console;

public class StartupConsoleExitCodeTest : ConsoleExitCodeTest
{
    public StartupConsoleExitCodeTest(ITestOutputHelper output) : base("startup", output)
    {
    }

    [Theory]
    [InlineData("factory-throws", "Simulated failure in factory.")]
    [InlineData("configure-throws", "Simulated failure in ConfigureConsole.")]
    public async Task Process_ShouldExitWithNonZero_WhenStartupFailsBeforeApplicationIsStarted(string scenario, string message)
    {
        var result = await RunAsync(scenario);

        AssertUnhandledException(result, message);
        Assert.Contains("resource: disposed", result.StandardOutput);
    }
}
