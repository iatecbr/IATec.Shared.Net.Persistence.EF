using IATec.Shared.EF.Repository.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Testcontainers.MySql;
using Xunit;

namespace IATec.Shared.Persistence.EF.Tests.MySql;

[Collection(MySqlCollection.Name)]
public sealed class PagePaginateMySqlTests(MySqlFixture fixture)
{
    [Fact]
    public async Task PaginateAsync_returns_zero_based_page_and_total_length()
    {
        await using var db = await fixture.CreateDatabaseAsync();

        var result = await db.Items
            .OrderBy(item => item.Id)
            .PaginateAsync(page: 1, limit: 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value.Length);
        Assert.Equal(new[] { 3, 4 }, result.Value.Rows.Select(item => item.Id));
    }

    [Fact]
    public async Task PaginateAsync_projects_only_the_requested_columns()
    {
        var sql = new List<string>();
        await using var db = await fixture.CreateDatabaseAsync(sql);
        sql.Clear();

        var result = await db.Items
            .OrderBy(item => item.Id)
            .PaginateAsync(
                page: 0,
                limit: 2,
                selector: item => new ItemDto(item.Id, item.Name));

        Assert.True(result.IsSuccess);
        Assert.Equal(
            new[] { new ItemDto(1, "first"), new ItemDto(2, "second") },
            result.Value.Rows);
        Assert.DoesNotContain(
            sql.Where(command => command.Contains("SELECT", StringComparison.OrdinalIgnoreCase)),
            command => command.Contains("Secret", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task PaginateAsync_returns_an_empty_page_when_query_has_no_rows()
    {
        await using var db = await fixture.CreateDatabaseAsync();

        var result = await db.Items
            .Where(item => item.Id < 0)
            .PaginateAsync(page: 0, limit: 10);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value.Length);
        Assert.Empty(result.Value.Rows);
    }

    [Fact]
    public async Task PaginateAsync_honors_cancellation()
    {
        await using var db = await fixture.CreateDatabaseAsync();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            db.Items.PaginateAsync(page: 0, limit: 10, cancellationToken: cancellation.Token));
    }

    [Theory]
    [InlineData(-1, 10, "Page")]
    [InlineData(0, 0, "Limit")]
    [InlineData(0, -1, "Limit")]
    [InlineData(int.MaxValue, 2, "offset")]
    public async Task PaginateAsync_rejects_invalid_page_parameters(
        int page,
        int limit,
        string expectedMessage)
    {
        await using var db = await fixture.CreateDatabaseAsync();

        var result = await db.Items.PaginateAsync(page, limit);

        Assert.True(result.IsFailed);
        Assert.Contains(expectedMessage, result.Errors[0].Message, StringComparison.OrdinalIgnoreCase);
    }

    public sealed record ItemDto(int Id, string Name);
}

public sealed class MySqlFixture : IAsyncLifetime
{
    private readonly MySqlContainer container = new MySqlBuilder("mysql:8.0.36")
        .WithDatabase("pagination_tests")
        .WithUsername("root")
        .WithPassword("root")
        .Build();

    public async Task InitializeAsync()
    {
        await container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await container.DisposeAsync();
    }

    public async Task<PaginationDbContext> CreateDatabaseAsync(List<string>? sql = null)
    {
        var connectionString = container.GetConnectionString();
        var optionsBuilder = new DbContextOptionsBuilder<PaginationDbContext>()
            .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

        if (sql is not null)
        {
            optionsBuilder.LogTo(sql.Add, LogLevel.Information);
        }

        var db = new PaginationDbContext(optionsBuilder.Options);
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        await SeedAsync(db);
        return db;
    }

    private static async Task SeedAsync(PaginationDbContext db)
    {
        db.Items.AddRange(
            new Item { Name = "first", Secret = "secret-1" },
            new Item { Name = "second", Secret = "secret-2" },
            new Item { Name = "third", Secret = "secret-3" },
            new Item { Name = "fourth", Secret = "secret-4" },
            new Item { Name = "fifth", Secret = "secret-5" });
        await db.SaveChangesAsync();
    }
}

public sealed class PaginationDbContext(DbContextOptions<PaginationDbContext> options)
    : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();
}

public sealed class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
}

[CollectionDefinition(Name)]
public sealed class MySqlCollection : ICollectionFixture<MySqlFixture>
{
    public const string Name = "mysql-integration";
}
