using System.Linq.Expressions;
using FluentResults;
using IATec.Shared.Application.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace IATec.Shared.EF.Repository.Extensions;

/// <summary>
/// Provides asynchronous pagination extensions for Entity Framework Core queries.
/// </summary>
public static class PagePaginate
{
    /// <summary>
    /// Paginates an EF Core query and projects the page with the specified expression.
    /// </summary>
    /// <typeparam name="TSource">The source entity or projection type.</typeparam>
    /// <typeparam name="TResult">The projected result type.</typeparam>
    /// <param name="query">The EF Core query to paginate.</param>
    /// <param name="page">The zero-based page index.</param>
    /// <param name="limit">The maximum number of items in the page.</param>
    /// <param name="selector">The expression projected by the database.</param>
    /// <param name="cancellationToken">The token used to cancel database operations.</param>
    /// <returns>The total length and the projected rows for the requested page.</returns>
    public static async Task<Result<Page<TResult>>> PaginateAsync<TSource, TResult>(
        this IQueryable<TSource> query,
        int page,
        int limit,
        Expression<Func<TSource, TResult>> selector,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(selector);

        var validationError = Validate(page, limit);
        if (validationError is not null)
        {
            return Result.Fail<Page<TResult>>(validationError);
        }

        var length = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        if (length == 0)
        {
            return Result.Ok(Page<TResult>.Set(0, []));
        }

        var offset = checked(page * limit);
        var rows = await query
            .Select(selector)
            .Skip(offset)
            .Take(limit)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return Result.Ok(Page<TResult>.Set(length, rows));
    }

    /// <summary>
    /// Paginates an EF Core query without changing its item type.
    /// </summary>
    /// <typeparam name="T">The query item type.</typeparam>
    /// <param name="query">The EF Core query to paginate.</param>
    /// <param name="page">The zero-based page index.</param>
    /// <param name="limit">The maximum number of items in the page.</param>
    /// <param name="cancellationToken">The token used to cancel database operations.</param>
    /// <returns>The total length and the rows for the requested page.</returns>
    public static async Task<Result<Page<T>>> PaginateAsync<T>(
        this IQueryable<T> query,
        int page,
        int limit,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationError = Validate(page, limit);
        if (validationError is not null)
        {
            return Result.Fail<Page<T>>(validationError);
        }

        var length = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        if (length == 0)
        {
            return Result.Ok(Page<T>.Set(0, []));
        }

        var offset = checked(page * limit);
        var rows = await query
            .Skip(offset)
            .Take(limit)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return Result.Ok(Page<T>.Set(length, rows));
    }

    private static string? Validate(int page, int limit)
    {
        if (page < 0)
        {
            return "Page must be greater than or equal to zero.";
        }

        if (limit <= 0)
        {
            return "Limit must be greater than zero.";
        }

        if ((long)page * limit > int.MaxValue)
        {
            return "The page offset is too large.";
        }

        return null;
    }
}
