using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Context
{
    internal static class QueryableExtensions
    {
        public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(
            this IQueryable<T> query,
            PaginationParameters paging,
            CancellationToken ct)
        {
            var totalCount = await query.CountAsync(ct);

            var items = await query.Skip((paging.Page - 1) * paging.PageSize)
                                   .Take(paging.PageSize)
                                   .ToListAsync(ct);
            return new PagedResponse<T>(items, paging.Page, paging.PageSize, totalCount);
        }
    }
}
