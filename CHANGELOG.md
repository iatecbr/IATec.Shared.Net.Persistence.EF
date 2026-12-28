# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.4.0-rc.2] - 2026-12-28

Release candidate that fixes the EF Core dependency of `1.4.0-rc.1`. There is no public API change.

### Fixed

- `1.4.0-rc.1` could not be used by a `net10.0` project with EF Core 9, such as a project created from `IATec.Standard.Net.Api.MySql` (`net10.0`, EF Core 9.0.12, Pomelo 9.0.0). Its `net10.0` dependency group required `Microsoft.EntityFrameworkCore` 10.0.8. A project that referenced EF Core 9 directly failed to restore with `NU1605`. A project that referenced only Pomelo 9 restored and built, then failed at run time with `MissingMethodException`.

### Changed

- The `net10.0` target now requires `Microsoft.EntityFrameworkCore` 9.0.12 or later, the same minimum as the `net9.0` target, instead of 10.0.8. The database provider of the consuming project decides whether EF Core 9 or EF Core 10 is restored. A `net10.0` project that relied on this package to bring EF Core 10.0.8 now gets the version required by its provider (10.0.4 with Npgsql 10.0.2) and must reference `Microsoft.EntityFrameworkCore` directly to use another version.
- The MySQL integration tests also run on `net10.0` with EF Core 9 and Pomelo 9.

## [1.4.0-rc.1] - 2026-12-28

Release candidate of 1.4.0 and the first version published after `1.3.0-RC1`. It depends on the prerelease `IATec.Shared.Application` 3.0.1-rc.1.

### Added

- `PagePaginate.PaginateAsync` in the `IATec.Shared.EF.Repository.Extensions` namespace, with one overload that keeps the item type and one that projects with a selector. Both run `CountAsync` and `ToListAsync`, accept a `CancellationToken` and return `Result<Page<T>>`. The selector is an `Expression<Func<TSource, TResult>>` applied before `Skip`/`Take`. A negative page, a non-positive limit or an offset above `int.MaxValue` returns a failed `Result`.
- `net9.0` target with EF Core 9.0.12, next to the existing `net10.0` target with EF Core 10.0.8, so the package works with providers that only support EF Core 9 (Pomelo MySQL).
- Package dependencies on `IATec.Shared.Application` (source of `FilterParams` and `Page<T>`) and `FluentResults` 4.0.0.
- Integration tests against real PostgreSQL and MySQL databases (Testcontainers) in `tests/`. They run locally and are not part of `azure-pipelines.yml`.
- `samples/IATec.Shared.Persistence.EF.Samples`, a runnable example for `Ordering` and both `PaginateAsync` overloads.
- The NuGet package now contains the README and declares the MIT license expression.

### Changed

- The package version is read from `eng/versions.json` (same convention as `IATec.Shared.Net.Report`) instead of the project file.
- Dependency versions are centralized in `Directory.Packages.props` and restored with committed lock files.

## [1.3.0-RC1] - 2026-11-04

### Changed
- Removed `ILogDispatcher` from the `GenericWriteRepository` constructor. Audit coordination was moved out of the core repository library so the repository remains responsible only for persistence operations.

## [1.2.0] - 2026-05-21

### Added

- Added XML documentation (`<summary>`) to all public classes and methods across the library (`GenericWriteRepository`, `GenericReadRepository`, `GenericRepositoryQuery`, `GenericTransaction`, `QueryableExtension`, `PersistenceExtension`) to improve IntelliSense for library consumers.

### Changed

- Updated package dependencies:
  - `IATec.Shared.Domain` to `2.0.0`
  - `IATec.Shared.Domain.EF` to `1.3.0`
  - `Microsoft.EntityFrameworkCore` to `10.0.8`

## [1.1.0] - 2026-01-12

### Changed

- Upgraded target framework to .NET 10.0.
- Updated package dependencies:
  - `Microsoft.EntityFrameworkCore` to `10.0.8`
  - `IATec.Shared.Domain` to `1.2.0`
  - `IATec.Shared.Domain.EF` to `1.2.0`

## [1.0.0] - 2025-09-03

### Added

- Implemented query ordering support in generic repositories.
- Added `IWriteRepository<T>` interface segregation for write operations.
- Added `ILogDispatcher` integration to automatically dispatch audit logs on entity changes.

### Changed

- Refactored generic repositories (`GenericReadRepository`, `GenericWriteRepository`, `GenericRepositoryQuery`) for clearer separation of concerns and improved API definitions.
- Converted `GenericWriteRepository` from abstract class with interface inheritance to a more cohesive pattern.
- Improved project metadata, namespace organization and package configuration.
- Updated pipeline configurations (Azure DevOps) for better build and release management.

### Removed

- Removed internal `SaveChangesAsync` call inside the `SaveLogAsync` helper method in `GenericWriteRepository` to prevent unintended premature database commits during batch operations.

## [0.0.1-RC2] - 2025

### Added

- Initial project scaffolding for Entity Framework generic repository and transaction abstractions.
- `GenericTransaction` class for managing EF Core database transactions with automatic commit/rollback semantics.
- `GenericReadRepository<T>` and `GenericWriteRepository<T>` base implementations.
- `QueryableExtension` with pagination helpers (`ToPagedListAsync`).
- Azure Pipelines CI/CD configuration.

### Changed

- Improved namespaces to follow `IATec.Shared.EF.Repository` convention.
- Enhanced generic transaction error handling and disposal patterns.
- Updated pipeline authentication and external feed access configurations.
