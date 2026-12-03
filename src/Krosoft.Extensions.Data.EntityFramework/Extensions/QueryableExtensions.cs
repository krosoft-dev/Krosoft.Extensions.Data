using AutoMapper;
using AutoMapper.QueryableExtensions;
using Krosoft.Extensions.Core.Models;
using Krosoft.Extensions.Data.Abstractions.Extensions;
using Krosoft.Extensions.Data.EntityFramework.Models;
using Microsoft.EntityFrameworkCore;

namespace Krosoft.Extensions.Data.EntityFramework.Extensions;

public static class QueryableExtensions
{
    public static async Task<PaginationResult<TOuput>> ToPaginationAsync<TEntity, TOuput>(this IQueryable<TEntity> query,
                                                                                          IPaginationRequest request,
                                                                                          IConfigurationProvider configurationProvider,
                                                                                          CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
                          .ProjectTo<TOuput>(configurationProvider)
                          .SortBy(request)
                          .Skip((request.PageNumber - 1) * request.PageSize)
                          .Take(request.PageSize)
                          .ToListAsync(cancellationToken);

        return new PaginationResult<TOuput>(items, totalCount, request.PageNumber, request.PageSize);
    }

    public static async Task<PaginationResult<T>> ToPaginationAsync<T>(this IQueryable<T> query,
                                                                       IPaginationRequest request,
                                                                       CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
                          .Skip((request.PageNumber - 1) * request.PageSize)
                          .Take(request.PageSize)
                          .ToListAsync(cancellationToken);

        return new PaginationResult<T>(items, totalCount, request.PageNumber, request.PageSize);
    }

    /// <summary>
    /// Tague la requête pour que le provider verrouille les lignes lues en ignorant celles déjà verrouillées
    /// (<c>FOR UPDATE SKIP LOCKED</c>). Sans provider qui gère ce tag, la requête est exécutée sans verrou.
    /// </summary>
    public static IQueryable<T> ForUpdateSkipLocked<T>(this IQueryable<T> query) =>
        query.TagWith(QueryTags.ForUpdateSkipLocked);
}