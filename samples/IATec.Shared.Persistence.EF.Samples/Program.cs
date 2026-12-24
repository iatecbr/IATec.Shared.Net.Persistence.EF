using IATec.Shared.EF.Repository.Extensions;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<SampleDbContext>()
    .UseInMemoryDatabase("pagination-sample")
    .Options;

await using var db = new SampleDbContext(options);
await db.Database.EnsureCreatedAsync();

db.Products.AddRange(
    new Product { Name = "Monitor A", IsActive = true },
    new Product { Name = "Monitor B", IsActive = true },
    new Product { Name = "Keyboard", IsActive = false });
await db.SaveChangesAsync();

using var cancellation = new CancellationTokenSource();
var orderedQuery = db.Products
    .AsNoTracking()
    .Ordering(
        orderDirection: "asc",
        orderBy: nameof(Product.Name),
        product => product.IsActive);

var projectedPage = await orderedQuery.PaginateAsync(
    page: 0,
    limit: 2,
    selector: product => new ProductSummary(product.Id, product.Name),
    cancellationToken: cancellation.Token);

var entityPage = await db.Products
    .AsNoTracking()
    .OrderBy(product => product.Id)
    .PaginateAsync(
        page: 0,
        limit: 2,
        cancellationToken: cancellation.Token);

if (projectedPage.IsFailed || entityPage.IsFailed)
{
    throw new InvalidOperationException("A paginação falhou no exemplo.");
}

Console.WriteLine($"Projeção: {projectedPage.Value.Rows.Count} linhas de {projectedPage.Value.Length}");
Console.WriteLine($"Sem projeção: {entityPage.Value.Rows.Count} entidades de {entityPage.Value.Length}");

public sealed class SampleDbContext(DbContextOptions<SampleDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed record ProductSummary(int Id, string Name);
