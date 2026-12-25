using System.Threading.Tasks;
using Xunit;

namespace Codebelt.Bootstrapper.Console;

public class MinimalConsoleExitCodeTest : ConsoleExitCodeTest
{
    public MinimalConsoleExitCodeTest(ITestOutputHelper output) : base("minimal", output)
    {
    }

    [Fact]
    public async Task Process_ShouldExitWithOne_WhenProgramFactoryThrows()
    {
        var result = await RunAsync("factory-throws");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Simulated failure in factory.", result.StandardOutput);
        AssertGracefulShutdown(result);
    }
}
