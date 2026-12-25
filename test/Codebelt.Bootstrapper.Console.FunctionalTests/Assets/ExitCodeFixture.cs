using System;
using Codebelt.Bootstrapper.Console.Assets;
using Xunit;

[assembly: AssemblyFixture(typeof(ExitCodeFixture))]

namespace Codebelt.Bootstrapper.Console.Assets;

/// <summary>
/// Restores the process-wide exit code that in-process tests of failing applications leave behind; the exit code itself is only asserted on child processes.
/// </summary>
public sealed class ExitCodeFixture : IDisposable
{
    private readonly int _exitCode = Environment.ExitCode;

    public void Dispose()
    {
        Environment.ExitCode = _exitCode;
    }
}
