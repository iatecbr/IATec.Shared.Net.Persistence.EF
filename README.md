# IATec.Shared.EF.Repository

Shared Entity Framework repository abstractions and implementations for .NET projects at IATec.

This library provides generic repository patterns, transaction management, and query extensions that help teams standardize data access layers across microservices and applications.

---

## Features

- **Generic Repositories**
  - `GenericReadRepository<T>` - Basic read operations (`GetAllAsync`, `GetByIdAsync`)
  - `GenericWriteRepository<T>` - Write operations (`AddAsync`, `UpdateAsync`, `RemoveAsync`, `AddRangeAsync`, `UpdateRangeAsync`, `RemoveRangeAsync`)
  - `GenericRepositoryQuery` - Flexible query construction with eager-loading support (`Include`)

- **Transaction Management**
  - `GenericTransaction` - Wrapper for EF Core database transactions (`BeginTransaction`, `CommitTransaction`, `RollbackTransaction`)

- **Query Extensions**
  - `QueryableExtension.Ordering<T>` - Dynamic ordering by property name with support for ascending/descending and secondary ordering
  - `PagePaginate.PaginateAsync` - Asynchronous EF Core pagination with database-side projection, cancellation and validation

- **Audit Logging** (optional)
  - Auditing is provided by the separate `IATec.Shared.Persistence.EF.AuditOutbox` package. When enabled via `AddAuditOutboxLog()`, a save-changes interceptor captures entity changes (Add, Update, Remove) and persists audit entries within the same transaction as the business operation. The core repositories themselves are audit-agnostic.

---

## Installation

Add the package reference to your `.csproj`:

```xml
<PackageReference Include="IATec.Shared.EF.Repository" Version="1.4.0-rc.1" />
```

---

## Dependencies

| Package | Version |
|---------|---------|
| `Microsoft.EntityFrameworkCore` | `9.0.12` (`net9.0`) / `10.0.8` (`net10.0`) |
| `FluentResults` | `4.0.0` |
| `IATec.Shared.Application` | `3.0.1-rc.1` |
| `IATec.Shared.Domain` | `2.0.0` |
| `IATec.Shared.Domain.EF` | `1.3.0` |

---

## Versioning

The package version is the value for `IATec.Shared.EF.Repository` in `eng/versions.json`. Dependency versions are centralized in `Directory.Packages.props` and restored with lock files. Package changes are recorded in `CHANGELOG.md` using independent Semantic Versioning entries.

---

## Quick Start

### 1. Register Services

In your `Program.cs` or startup configuration:

```csharp
using IATec.Shared.EF.Repository.Configurations;

// Register GenericRepositoryQuery scoped to your DbContext
builder.Services.AddAdditionalPersistenceData<ApplicationDbContext>();

// Register your custom repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductTransaction, ProductTransaction>();
```

### 2. Create Custom Repositories

```csharp
using IATec.Shared.EF.Repository.Repositories;

public class ProductRepository(ApplicationDbContext context)
    : GenericWriteRepository<Product>(context), IProductRepository
{
    // Add custom query methods here
}
```

### 3. Use in Services / Handlers

```csharp
public class ProductService(IProductRepository repository)
{
    public async Task CreateAsync(Product product)
    {
        await repository.AddAsync(product);
        await repository.SaveChangesAsync();
    }

    public async Task CreateBatchAsync(IEnumerable<Product> products)
    {
        await repository.AddRangeAsync(products);
        await repository.SaveChangesAsync();
    }
}
```

### 4. Paginate EF Core queries

Use the pagination extension from the persistence package after composing and ordering the query:

```csharp
using IATec.Shared.EF.Repository.Extensions;

var result = await query
    .OrderBy(item => item.Id)
    .PaginateAsync(
        page: filter.Page,
        limit: filter.Limit,
        selector: item => new ProductDto
        {
            Id = item.Id,
            Name = item.Name
        },
        cancellationToken: cancellationToken);
```

`PaginateAsync` executes the count and page queries asynchronously, applies the selector in the EF Core query, and rejects negative pages, non-positive limits and overflowing offsets.

### 5. Samples

`samples/IATec.Shared.Persistence.EF.Samples` is a runnable console project demonstrating `Ordering` and both `PaginateAsync` overloads.

```bash
dotnet run --project samples/IATec.Shared.Persistence.EF.Samples
```

### 6. Integration tests

The solution contains real-database test projects:

- `IATec.Shared.Persistence.EF.Tests.PostgreSql`: .NET 10, EF Core 10 and PostgreSQL.
- `IATec.Shared.Persistence.EF.Tests.MySql`: .NET 9, EF Core 9 and MySQL/Pomelo.

The tests use Testcontainers and need a container runtime. They are not run by `azure-pipelines.yml`, because the `IATec-Builds-Agents` pool has no container runtime, so run them locally before publishing. With Podman on macOS, start the Podman machine and point Testcontainers to its socket with the resource reaper disabled:

```bash
export DOCKER_HOST="unix://$(podman machine inspect --format '{{.ConnectionInfo.PodmanSocket.Path}}')"
export TESTCONTAINERS_RYUK_DISABLED=true
dotnet test IATec.Shared.Persistence.EF.sln --configuration Release
```

The MySQL test targets `net9.0` because Pomelo 9 is the current provider compatible with EF Core 9. The `RollForward` setting lets the test run on a machine that has only the .NET 10 runtime installed.

---

## Transaction Usage

```csharp
public class ProductTransaction(ApplicationDbContext context)
    : GenericTransaction(context), IProductTransaction
{
}

// Usage
public async Task TransferAsync(int fromId, int toId, decimal amount)
{
    try
    {
        transaction.BeginTransaction();
        // ... perform operations ...
        await repository.SaveChangesAsync();
        transaction.CommitTransaction();
    }
    catch
    {
        transaction.RollbackTransaction();
        throw;
    }
}
```

---

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for version history.

---

## License

Copyright © IATec Solutions. All rights reserved.
