# Changelog

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

For more details, please refer to `PackageReleaseNotes.txt` on a per assembly basis in the `.nuget` folder.

## [6.0.2] - 2026-12-25

This patch release corrects how console applications report failure to the operating system. Applications that previously logged a fatal error yet exited with 0 now exit with a nonzero code, so CI/CD pipelines, scheduled tasks and scripts that relied on the false success may start to report failures.

### Changed

- `RunAsync` in both console programming models receives a token that is canceled when shutdown is requested; previously the token was never canceled once the host had started,
- `ConsoleHostedService` and `MinimalConsoleHostedService` classes in the Codebelt.Bootstrapper.Console namespace wait for `RunAsync` to end during shutdown, limited by `HostOptions.ShutdownTimeout` (30 seconds by default), so an application that ignores its token takes longer to stop,
- `ConsoleHostedService` and `MinimalConsoleHostedService` classes in the Codebelt.Bootstrapper.Console namespace log a warning and exit with 1, or the nonzero `Environment.ExitCode` already assigned, when `RunAsync` has not ended by the time `HostOptions.ShutdownTimeout` expires; this includes an application that awaits `IHost.StopAsync` from within `RunAsync`, which should call `IHostApplicationLifetime.StopApplication` instead.

### Fixed

- `ConsoleHostedService` and `MinimalConsoleHostedService` classes in the Codebelt.Bootstrapper.Console namespace to exit with 1, or the nonzero `Environment.ExitCode` already assigned, when an exception escapes `RunAsync`, including an `OperationCanceledException` that is unrelated to a requested shutdown,
- `ConsoleHostedService` class in the Codebelt.Bootstrapper.Console namespace to shut down with a failure exit code, instead of waiting forever, when the startup factory returns null,
- `MinimalConsoleHostedService` class in the Codebelt.Bootstrapper.Console namespace to shut down with a failure exit code when the program factory returns null (previously reported as success) or throws (previously waited forever),
- Both hosted services to shut down with a failure exit code, instead of waiting forever, when a previously assigned `OnApplicationStartedCallback` throws or when logging the fatal error itself fails,
- Both hosted services to run the application, instead of waiting forever, when `IHostLifetimeEvents.OnApplicationStartedCallback` is replaced after the hosted service has started,
- README examples of the Codebelt.Bootstrapper.Console and Codebelt.Bootstrapper.Worker packages that referenced the lifetime callbacks as static members of `BootstrapperLifetime`.

## [6.0.1] - 2026-12-19

This patch release upgrades package dependencies for .NET 10 and .NET 11, reconfigures the xunit runner package for test projects, and replaces the single CI pipeline with split pull request, verification, release, and deploy workflows. It also changes the service update automation, adds DocFX run-action scripts to API examples, and removes the local DocFX image files.

### Added

- GitHub Actions workflows for pull requests, shared verification, release assurance, prereleases, releases, and deployments,
- Codecov configuration that excludes the `test` folder from coverage,
- DocFX run-action scripts generated at build time from a checked-in manifest, with native and Docker script links on API examples,
- DocFX completion scripts used by release preflight, and tests for the DocFX image and run-action generation.

### Changed

- Upgraded `Cuemon.Core`, `Cuemon.Extensions.Hosting`, and `Codebelt.Extensions.Swashbuckle.AspNetCore` from 11.0.0 to 11.0.1, `Codebelt.Coverlet.MTP` from 11.0.0 to 11.1.0, and `Codebelt.Extensions.Xunit.App` from 13.0.0 to 13.0.1,
- Upgraded `Microsoft.NET.Test.Sdk` from 18.12.0 to 18.13.0, `xunit.v3` and `xunit.v3.runner.console` from 4.0.3 to 4.0.4, `xunit.runner.visualstudio` from 4.0.1 to 4.0.2, and `SonarAnalyzer.CSharp` from 10.36.0.15337 to 10.38.0.16364,
- Upgraded the .NET 10 declarations of `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation`, `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.DependencyInjection.Abstractions`, and `Microsoft.Extensions.Hosting` from 10.0.15 to 10.0.16, and the .NET 11 declarations from 11.0.0 to 11.0.1,
- Configured `xunit.v3.runner.console` as a private asset in `Directory.Build.props`, so it no longer flows transitively to consumers of the test projects,
- Service update workflow reads hyphenated `source-repo` and `source-version` payload keys with a fallback to the legacy underscore keys, validates both, fails when an existing update branch differs from the new update, and exits without a new pull request when one is already open,
- Downstream dispatch workflow runs the release assurance check before dispatching, and sends hyphenated `source-repo` and `source-version` payload keys,
- NuGet bump script rejects versions that are not stable `MAJOR.MINOR.PATCH`, removes the Carter package mapping, and reads and writes `Directory.Packages.props` as UTF-8,
- DocFX image build uses the shared `codebeltnet/docfx:2` builder image and passes signing properties based on whether `bootstrapper.snk` exists,
- DocFX metadata build no longer pins `TargetFramework` to `net10.0`, and loads the `templates/modern` template with the run-action assets,
- API example sections on 13 type pages link to the native and Docker run-action scripts, and `BootstrapperLogMessages` gains an example,
- README CI badge points at the `pr.yml` workflow,
- `.gitignore` excludes the generated `/.docfx/run-actions/` directory.

### Removed

- The `ci-pipeline.yml` workflow, replaced by the split workflows,
- The `Dockerfile.docfx` and `nginx.conf` files used by the local DocFX image.

## [6.0.0] - 2026-11-12

This major release adds .NET 11 support, drops .NET 9 support, updates the .NET and test dependency baselines, and refreshes the CI, documentation hosting, and release automation workflows.

### Added

- .NET 11 targets for libraries and tests, with corresponding .NET 11 package declarations,
- `SonarAnalyzer.CSharp` 10.36.0.15337 as a private analyzer for non-test projects.

### Changed

- Updated `Cuemon.Core` and `Cuemon.Extensions.Hosting` from 10.8.1 to 11.0.0, `Codebelt.Coverlet.MTP` from 10.1.0 to 11.0.0, `Codebelt.Extensions.Swashbuckle.AspNetCore` from 10.3.0 to 11.0.0, and `Codebelt.Extensions.Xunit.App` from 12.0.2 to 13.0.0,
- Updated `Microsoft.NET.Test.Sdk` from 18.11.0 to 18.12.0, `Microsoft.Testing.Extensions.HangDump` from 2.5.1 to 2.5.3, and `xunit.v3` and `xunit.v3.runner.console` from 4.0.2 to 4.0.3,
- Updated the .NET 10 declarations for `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation`, `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.DependencyInjection.Abstractions`, and `Microsoft.Extensions.Hosting` from 10.0.13 to 10.0.15; added .NET 11 declarations at 11.0.0 for those packages,
- Moved Linux CI jobs to Ubuntu 26.04 and configured separate Docker test environments for .NET 10 and .NET 11,
- Updated service-update automation to retain explicitly planned versions, validate release dates, and update existing matching changelog sections,
- Pinned Scorecard workflow actions to upstream release commits,
- Updated package availability and contributor guidance for the supported frameworks and test environments,
- Configured immutable caching for successful and 304 fingerprinted documentation asset responses, no-store for errors, and complete responses without byte ranges.

### Removed

- The .NET 9 library and test targets; consumers must target .NET 10 or later,
- The .NET 9 conditional version declarations for `Microsoft.AspNetCore.OpenApi`, `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation`, `Microsoft.Extensions.Configuration`, `Microsoft.Extensions.DependencyInjection.Abstractions`, and `Microsoft.Extensions.Hosting`,
- The repository's benchmark prompt.

## [5.2.3] - 2026-10-18

This patch release updates dependencies, aligns MTP coverage and hang diagnostics with the shared CI workflow, and refreshes documentation hosting and contributor guidance.

### Added

- Codebelt.Coverlet.MTP 10.1.0 and Microsoft.Testing.Extensions.HangDump 2.5.1 in the shared test dependencies for OpenCover coverage and hang diagnostics,
- DocFX nginx configuration on port 8080, with immutable caching for fingerprinted assets and disabled caching for stable URLs.

### Changed

- Codebelt.Extensions.Swashbuckle.AspNetCore from 10.2.6 to 10.3.0, Codebelt.Extensions.Xunit.App from 12.0.1 to 12.0.2, and Cuemon.Core and Cuemon.Extensions.Hosting from 10.7.1 to 10.8.1,
- Microsoft.NET.Test.Sdk from 18.10.1 to 18.11.0, xunit.v3 and xunit.v3.runner.console from 4.0.1 to 4.0.2, and xunit.runner.visualstudio from 4.0.0 to 4.0.1,
- Microsoft.AspNetCore.OpenApi, Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation, Microsoft.Extensions.Configuration, Microsoft.Extensions.DependencyInjection.Abstractions, and Microsoft.Extensions.Hosting from 9.0.20 to 9.0.21 for net9.0 and from 10.0.12 to 10.0.13 for net10.0,
- DocFX hosting uses DHI nginx images and the codebeltnet/docfx:2 image; API members use separate pages, the Microsoft-style template is included, and the site has a monthly sitemap,
- Detailed test, benchmark, and XML documentation instructions moved from .github/copilot-instructions.md into AGENTS.md with their scopes and examples preserved; active guidance references now point to AGENTS.md,
- Contributor test commands use the MTP --project option,
- Service-update version selection uses the latest stable Git tag, reuses a pending TBD release, and updates an existing matching changelog section.

### Removed

- Direct Microsoft.Testing.Extensions.CodeCoverage dependency from the shared MTP test configuration.

## [5.2.2] - 2026-09-15

This is a patch release focused on test infrastructure modernization, comprehensive dependency updates, and enhanced contributing guidelines.

### Changed

- Test infrastructure migrated from coverlet to Microsoft.Testing.Extensions.CodeCoverage integrated with xunit v4 and Microsoft.Testing.Platform,
- Codebelt.Extensions.Xunit.App upgraded from 11.2.1 to 12.0.1 for xunit v4 compatibility,
- xunit test framework packages upgraded to v4 (xunit.v3 from 3.2.2 to 4.0.1, xunit.v3.runner.console from 3.2.2 to 4.0.1, xunit.runner.visualstudio from 3.1.5 to 4.0.0),
- MinVer from 7.0.0 to 8.0.0,
- NuGet dependencies upgraded to latest compatible versions: Codebelt.Extensions.Swashbuckle.AspNetCore from 10.2.5 to 10.2.6, Cuemon.Core and Cuemon.Extensions.Hosting from 10.7.0 to 10.7.1, Microsoft.NET.Test.Sdk from 18.9.0 to 18.10.1, and net9/net10 Microsoft.AspNetCore and Microsoft.Extensions packages to latest patch releases,
- Contributing guidelines restructured with comprehensive documentation for build, test, package, and infrastructure workflows including test matrix details and environment requirements.

### Removed

- coverlet.msbuild and coverlet.collector code coverage tools replaced by integrated Microsoft.Testing.Extensions.CodeCoverage.

## [5.2.1] - 2026-08-17

This is a patch release focused on repository-wide editorconfig conventions, compatible dependency upgrades, and a consolidated Docker test environment.

### Added

- Root `.editorconfig` conventions for UTF-8 encoding, LF line endings, indentation, and analyzer and IDE defaults.

### Changed

- All NuGet dependencies upgraded to the latest compatible versions: Codebelt.Extensions.Swashbuckle.AspNetCore from 10.2.4 to 10.2.5, Codebelt.Extensions.Xunit.App from 11.1.2 to 11.2.1, Cuemon.Core and Cuemon.Extensions.Hosting from 10.5.5 to 10.7.0, Microsoft.NET.Test.Sdk from 18.8.1 to 18.9.0, net9 Microsoft.AspNetCore and Microsoft.Extensions packages from 9.0.18 to 9.0.19, and net10 equivalents from 10.0.10 to 10.0.11,
- Docker test environments consolidated from separate net9 and net10 runner images to the shared `codebeltnet/ubuntu-testrunner:8-9-10-11` image.

## [5.2.0] - 2026-07-27

This is a minor release introducing command-line context infrastructure, comprehensive test coverage for console hosted services, dependency updates, and build configuration hardening.

### Added

- CommandLineContext class in the Codebelt.Bootstrapper namespace to encapsulate command-line arguments for convenient access,
- Comprehensive unit test coverage for CommandLineContext, ConsoleHostedService, and MinimalConsoleHostedService to ensure robust argument handling and service lifecycle management.

### Changed

- All NuGet dependencies upgraded to latest stable releases: Codebelt.Extensions.Swashbuckle.AspNetCore to 10.2.4, Codebelt.Extensions.Xunit.App to 11.1.2, Cuemon.Core and Cuemon.Extensions.Hosting to 10.5.5, Microsoft.NET.Test.Sdk to 18.8.1, and all Microsoft.AspNetCore and Microsoft.Extensions packages for net9 (9.0.18) and net10 (10.0.10) to latest patch releases,
- Build analyzer configuration enhanced with warning suppressions (7035, CA2260, S6618), code style enforcement enabled in build process, and MinVer tag prefix configured to 'v',
- ConsoleHostedService and MinimalConsoleHostedService refactored to extract nested callback logic into focused private methods (StartRunAsync, RunAsync, ResolveLogger, LogRunAsyncStarted, LogUnableToActivate, LogFatalError) for improved code clarity, testability, and maintainability,
- DocFX nginx base image adjusted to 1.31-alpine to use stable release channel for documentation build infrastructure.

## [5.1.2] - 2026-07-01

This is a patch release focused on dependency upgrades for security and stability, comprehensive API documentation enhancements, and CI pipeline robustness improvements.

### Changed

- All NuGet dependencies upgraded to latest patch versions: Codebelt.Extensions.Swashbuckle.AspNetCore to 10.2.3, Codebelt.Extensions.Xunit.App to 11.1.1, Cuemon.Core and Cuemon.Extensions.Hosting to 10.5.4, Microsoft.NET.Test.Sdk to 18.7.0, and all Microsoft.AspNetCore and Microsoft.Extensions packages for net9 (9.0.17) and net10 (10.0.9) to latest patch releases,
- DocFX configuration refactored to separate type/namespace overwrite files from conceptual content while maintaining inclusion in build process,
- AGENTS.md expanded with comprehensive DocFX maintenance section covering type/namespace documentation requirements, realistic code examples, TFM-selection patterns, verification workflows, and completion gates,
- DocFX nginx base image bumped to 1.31.2.

### Fixed

- CI deployment job conditional refined to use explicit job-result checks (`always() + needs.<job>.result == 'success'`) instead of simple skip predicates, ensuring skipped optional jobs (such as disabled macOS matrix) do not suppress deployment while keeping failures in required jobs from proceeding.

## [5.1.1] - 2026-06-06

This is a service update that focuses on package dependencies.

## [5.1.0] - 2026-05-28

This is a minor release focused on environment configuration defaults for local development, expanded test coverage to 95%, dependency updates, and CI/CD improvements for macOS testing.

### Added

- UseBootstrapperEnvironmentDefaults extension method on IHostApplicationBuilder to add conventional environment defaults and user secrets for local development,
- UseBootstrapperEnvironmentDefaults extension method on IHostBuilder to add user secrets for local development,
- Comprehensive test coverage across bootstrapper console, web, and worker modules including program creation, startup configuration, hosted service initialization, and lifetime management.

### Changed

- Microsoft.NET.Test.Sdk bumped from 18.4.0 to 18.6.0,
- coverlet.collector and coverlet.msbuild bumped from 10.0.0 to 10.0.1,
- Target framework packages updated to latest available versions for net9 and net10,
- DocFX base image updated from nginx 1.30.0-alpine to 1.31.0-alpine,
- CI pipeline enhanced with optional macOS test matrix for X64 and ARM64 architectures across Debug and Release configurations.

## [5.0.7] - 2026-04-18

This is a service update that focuses on package dependencies.

## [5.0.6] - 2026-03-29

This is a patch release covering routine dependency updates across all supported target frameworks, tooling maintenance, and CI pipeline improvements.

### Changed

- Microsoft.AspNetCore.OpenApi, Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation, Microsoft.Extensions.Configuration, Microsoft.Extensions.DependencyInjection.Abstractions, and Microsoft.Extensions.Hosting bumped to 9.0.14 for net9 and to 10.0.5 for net10,
- coverlet.collector and coverlet.msbuild bumped to 8.0.1,
- DocFX image updated from 2.78.4 to 2.78.5 in Dockerfile.docfx,
- Bootstrap CSS distribution assets refreshed in MinimalWebApp and MinimalWebMvc sample applications,
- CI pipeline updated to consume jobs-nuget-push@v3,
- Test environment configuration split into separate Docker entries for net9 and net10 with discrete versioned image tags,
- PackageReleaseNotes injection in Directory.Build.targets simplified to use System.IO.File::ReadAllText instead of ReadLinesFromFile,
- bump-nuget.py extended with a carter source-package mapping for Codebelt.Extensions.Carter.

## [5.0.5] - 2026-03-01

This is a service update that focuses on package dependencies.

## [5.0.4] - 2026-02-21

This is a service update that focuses on package dependencies.

## [5.0.3] - 2026-02-15

This is a service update that focuses on package dependencies.

## [5.0.2] - 2025-12-17

This is a service update that primarily focuses on fixing an issue related to MinimalConsoleProgram generics support.

### Fixed

- MinimalConsoleProgram class in the Codebelt.Bootstrapper.Console namespace was extended to also supports generics like its ConsoleProgram counterpart (but limited to ProgramRoot).

## [5.0.1] - 2025-12-07

This is a service update that primarily focuses on fixing issues related to host lifetime status message suppression.

### Fixed

- ConsoleHostedService class in the Codebelt.Bootstrapper.Console namespace to properly handle suppression of host lifetime status messages when configured to do so,
- MinimalConsoleHostedService class in the Codebelt.Bootstrapper.Console namespace to properly handle suppression of host lifetime status messages when configured to do so.

## [5.0.0] - 2025-11-14

This is a major release that focuses on adapting the latest `.NET 10` release (LTS) in exchange for current `.NET 8` (LTS).

> To ensure access to current features, improvements, and security updates, and to keep the codebase clean and easy to maintain, we target only the latest long-term (LTS), short-term (STS) and (where applicable) cross-platform .NET versions.

## [4.0.6] - 2025-10-20

This is a service update that focuses on package dependencies.

## [4.0.5] - 2025-09-15

This is a service update that focuses on package dependencies.

## [4.0.4] - 2025-08-20

This is a service update that focuses on package dependencies.

## [4.0.3] - 2025-07-11

This is a service update that focuses on package dependencies.

## [4.0.2] - 2025-06-16

This is a service update that focuses on package dependencies.

## [4.0.1] - 2025-05-25

This is a service update that focuses on package dependencies.

## [4.0.0] - 2025-04-12

This major release revisits and refines some of the earlier design decisions to offer a more consistent and flexible API. It also brings forward improvements to reliability and maintainability.

### Added

- IHostLifetimeEvents interface in the Codebelt.Bootstrapper namespace that provides a convenient way to be notified of host lifetime events.

### Changed

- BootstrapperLifetime class in the Codebelt.Bootstrapper namespace to implement IHostLifetimeEvents and hereby removing static equivalents (breaking change),
- UseBootstrapperStartup method on the HostApplicationBuilderExtensions class in the Codebelt.Bootstrapper namespace to extend IHostApplicationBuilder instead of HostApplicationBuilder (breaking change),
- UseBootstrapperProgram method on the HostApplicationBuilderExtensions class in the Codebelt.Bootstrapper.Console namespace to extend IHostApplicationBuilder instead of HostApplicationBuilder (breaking change),
- UseMinimalConsoleProgram method on the HostApplicationBuilderExtensions class in the Codebelt.Bootstrapper.Console namespace to extend IHostApplicationBuilder instead of HostApplicationBuilder (breaking change).

### Removed

- HostedServiceExtensions class in the Codebelt.Bootstrapper namespace (breaking change),
- WebApplicationBuilderExtensions class in the Codebelt.Bootstrapper.Web namespace (breaking change).

### Fixed

- BootstrapperLifetime class in the Codebelt.Bootstrapper namespace to disregard SuppressStatusMessages and always assign callbacks to members of IHostLifetimeEvents.

## [3.0.1] - 2025-01-31

This is a service update that primarily focuses on package dependencies and minor improvements.

## [3.0.0] - 2024-11-13

This major release is first and foremost focused on ironing out any wrinkles that have been introduced with .NET 9 preview releases so the final release is production ready together with the official launch from Microsoft.

Highlighted features included in this release:

- Support for consistent use of `Minimal` equivalents to all Program/Startup pairs of bootstrapper application roles.

### Added

- RunAsync (abstract method) to the ConsoleStartup class in the Codebelt.Bootstrapper.Console namespace,
- ConfigureConsole (virtual method) to the ConsoleStartup class in the Codebelt.Bootstrapper.Console namespace,
- HostApplicationBuilderExtensions class in the Codebelt.Bootstrapper namespace that consist of extension methods for the IHostApplicationBuilder interface: UseBootstrapperLifetime,
- HostedServiceExtensions class in the Codebelt.Bootstrapper namespace that consist of extension methods for the IHostedService interface: WaitForApplicationStartedAnnouncementAsync,
- HostApplicationBuilderExtensions class in the Codebelt.Bootstrapper.Console namespace that consist of extension methods for the HostApplicationBuilder class: UseBootstrapperProgram and UseMinimalConsoleProgram,
- IProgramFactory interface in the Codebelt.Bootstrapper.Console namespace that provides an interface for initializing services and middleware used by an application,
- MinimalConsoleHostedService class in the Codebelt.Bootstrapper.Console namespace that provides a console application that is managed by its host,
- MinimalConsoleProgram class in the Codebelt.Bootstrapper.Console namespace that provides the base entry point of an application optimized for console applications,
- ProgramFactory class in the Codebelt.Bootstrapper.Console namespace that is the default implementation of IProgramFactory,
- MinimalWebProgram class in the Codebelt.Bootstrapper.Web namespace that is the entry point of an application optimized for web applications,
- WebApplicationBuilderExtensions class in the Codebelt.Bootstrapper.Web namespace that consist of extension methods for the WebApplicationBuilder class: UseBootstrapperLifetime,
- MinimalWorkerProgram class in the Codebelt.Bootstrapper.Worker namespace that is the entry point of an application optimized for worker applications.

### Changed

- Dependencies to latest and greatest with respect to TFM,
- ConsoleHostedService class in the Codebelt.Bootstrapper.Console namespace to provide a significantly better developer experience,
- BootstrapperLifetime in the Codebelt.Bootstrapper namespace to support adhering to ConsoleLifetimeOptions,
- UseBootstrapperStartup method on the HostBuilderExtensions class in the Codebelt.Bootstrapper namespace to be generic (breaking change),
- IStartupFactory interface in the Codebelt.Bootstrapper namespace to be generic and reference an instance of TStartup (breaking change),
- ProgramRoot class in the Codebelt.Bootstrapper namespace to have zero members (breaking change),
- StartupFactory class in the Codebelt.Bootstrapper namespace to use generic IStartupFactory{TStartup} interface (breaking change).

### Removed

- Support for TFM .NET 6 (LTS),
- Run (abstract method) from the ConsoleStartup class located in the Codebelt.Bootstrapper.Console namespace (breaking change),
- ILogger{TStartup} argument from the ConsoleHostedService class in the Codebelt.Bootstrapper.Console namespace (breaking change).

## [2.0.0] - 2024-09-08

### Changed

- Dependencies to latest and greatest with respect to TFM,
- WebStartup class in the Codebelt.Bootstrapper.Web namespace to provide a new abstraction; ConfigurePipeline(IApplicationBuilder) and removed ILogger parameter from Configure method (breaking change).

### Removed

- Support for TFM .NET 7 (STS).


## [1.3.0] - 2024-02-11

### Changed

- Dependencies to latest and greatest with respect to TFM.

## [1.2.0] - 2023-12-15

### Added

- Support for TFM .NET 8 (LTS).

### Changed

- Dependencies to latest and greatest with respect to TFM.

## [1.1.0] - 2022-11-09

### Added

- Support for TFM .NET 7 (STS).

### Changed

- Dependencies to latest and greatest with respect to TFM.

### Removed

- Support for TFM .NET 5 (STS).

## [1.0.1] - 2021-12-29

### Added

- Support for TFM .NET 6 (LTS).

### Changed

- Dependencies to latest and greatest with respect to TFM,
- Namespace from Codebelt.Bootstrapper.Common to Codebelt.Bootstrapper.Console (breaking change).

### Fixed

- Non-critical bug in the ConsoleHostedService class located in the Codebelt.Bootstrapper.Console namespace.

## [1.0.0] - 2021-07-05

### Added

- BootstrapperLifetime class in the Codebelt.Bootstrapper namespace that listens for Ctrl+C or SIGTERM and initiates shutdown,
- HostBuilderExtensions class in the Codebelt.Bootstrapper namespace that consist of extension methods for the IHostBuilder interface: UseBootstrapperLifetime, UseBootstrapperStartup,
- IStartupFactory interface in the Codebelt.Bootstrapper namespace that provides an interface for initializing services and middleware used by an application,
- ProgramRoot class in the Codebelt.Bootstrapper namespace that is the base entry point of an application responsible for registering its StartupRoot partner,
- StartupFactory class in the Codebelt.Bootstrapper namespace that is the default implementation of IStartupFactory,
- StartupRoot class in the Codebelt.Bootstrapper namespace that provides the base class of a conventional based Startup class,
- ConsoleHostedService class in the Codebelt.Bootstrapper.Common namespace that provides a console application that is managed by its host,
- ConsoleProgram class in the Codebelt.Bootstrapper.Common namespace that is the base entry point of an application responsible for registering its ConsoleStartup partner,
- ConsoleStartup interface in the Codebelt.Bootstrapper.Common namespace that provides the base class of a conventional based Startup class for a console application,
- HostBuilderExtensions class in the Codebelt.Bootstrapper.Common namespace that consist of extension methods for the IHostBuilder interface: UseConsoleStartup,
- WebProgram class in the Codebelt.Bootstrapper.Web namespace that is the entry point of an application responsible for registering its WebStartup partner,
- WebStartup class in the Codebelt.Bootstrapper.Web namespace that provides the base class of a conventional based Startup class for web applications,
- HostBuilderExtensions class in the Codebelt.Bootstrapper.Worker namespace that consist of extension methods for the IHostBuilder interface: UseWorkerStartup,
- WorkerProgram class in the Codebelt.Bootstrapper.Worker namespace that is the base entry point of an application responsible for registering its WorkerStartup partner,
- WorkerStartup interface in the Codebelt.Bootstrapper.Worker namespace that provides the base class of a conventional based Startup class for a console application.

[6.0.2]: https://github.com/codebeltnet/bootstrapper/compare/v6.0.1...v6.0.2
[6.0.1]: https://github.com/codebeltnet/bootstrapper/compare/v6.0.0...v6.0.1
[6.0.0]: https://github.com/codebeltnet/bootstrapper/compare/v5.2.3...v6.0.0
[5.2.3]: https://github.com/codebeltnet/bootstrapper/compare/v5.2.2...v5.2.3
[5.2.2]: https://github.com/codebeltnet/bootstrapper/compare/v5.2.1...v5.2.2
[5.2.1]: https://github.com/codebeltnet/bootstrapper/compare/v5.2.0...v5.2.1
[5.2.0]: https://github.com/codebeltnet/bootstrapper/compare/v5.1.2...v5.2.0
[5.1.2]: https://github.com/codebeltnet/bootstrapper/compare/v5.1.1...v5.1.2
[5.1.1]: https://github.com/codebeltnet/bootstrapper/compare/v5.1.0...v5.1.1
[5.1.0]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.7...v5.1.0
[5.0.7]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.6...v5.0.7
[5.0.6]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.5...v5.0.6
[5.0.5]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.4...v5.0.5
[5.0.4]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.3...v5.0.4
[5.0.3]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.2...v5.0.3
[5.0.2]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.1...v5.0.2
[5.0.1]: https://github.com/codebeltnet/bootstrapper/compare/v5.0.0...v5.0.1
[5.0.0]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.6...v5.0.0
[4.0.6]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.5...v4.0.6
[4.0.5]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.4...v4.0.5
[4.0.4]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.3...v4.0.4
[4.0.3]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.2...v4.0.3
[4.0.2]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.1...v4.0.2
[4.0.1]: https://github.com/codebeltnet/bootstrapper/compare/v4.0.0...v4.0.1
[4.0.0]: https://github.com/codebeltnet/bootstrapper/compare/v3.0.1...v4.0.0
[3.0.1]: https://github.com/codebeltnet/bootstrapper/compare/v3.0.0...v3.0.1
[3.0.0]: https://github.com/codebeltnet/bootstrapper/compare/v2.0.0...v3.0.0
[2.0.0]: https://github.com/codebeltnet/bootstrapper/compare/v1.3.0...v2.0.0
