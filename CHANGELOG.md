# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.4.1-rc.1] - 2026-12-24

### Added
- Added `samples/IATec.Shared.Persistence.EF.Samples`, a runnable example for `Ordering` and both `PaginateAsync` overloads.

### Changed
- Moved package version ownership to `eng/versions.json`, matching the independent package versioning convention used by `IATec.Shared.Net.Report`.
- Centralized dependency versions in `Directory.Packages.props` and committed restore lock files.
- Updated package metadata to include the root README and MIT license expression.
- Updated the README with the Samples entry point, version source, provider matrix and API coverage.

## [1.4.0] - 2026-12-24
### Added
- Added `PagePaginate.PaginateAsync` in the `IATec.Shared.EF.Repository.Extensions` namespace.
- Added database-side expression projection, asynchronous EF Core execution, cancellation support and validation for page parameters.
- Added `IATec.Shared.Application` 3.0.0 as the source of `FilterParams` and `Page<T>`.
- Multi-targeted the package for `net9.0`/EF Core 9 and `net10.0`/EF Core 10 so MySQL/Pomelo and PostgreSQL/Npgsql can be tested against compatible provider versions.
- Added real-database integration test projects for PostgreSQL and MySQL using Testcontainers.

### Changed
- `IATec.Shared.Persistence.EF` now publishes as `IATec.Shared.EF.Repository` version `1.4.0`.

## [1.3.0-RC1] - 2026-11-04

### Changed
- Removed `ILogDispatcher` from the `GenericWriteRepository` constructor. Audit coordination was moved out of the core repository library so the repository remains responsible only for persistence operations.

## [1.3.0] - 2026-09-22

### Fixed
- Fixed audit owner resolution for added entities: the owner is now resolved after persistence, when database-generated identity values are available, while log content is captured before saving for deleted entities.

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
