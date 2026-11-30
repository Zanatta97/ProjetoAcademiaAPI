using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Common
{
    /// <summary>
    /// Página de resultados devolvida pela API, com os itens e os metadados de paginação.
    /// </summary>
    /// <remarks>
    /// Record para garantir a imutabilidade dos dados e a comparação por valor.
    /// Escrito na forma posicional porque o compilador gera as propriedades como
    /// <c>public { get; init; }</c> e o construtor: o System.Text.Json só serializa propriedades
    /// públicas. Os campos calculados ficam no corpo, como propriedades só de leitura.
    /// </remarks>
    /// <typeparam name="T">O tipo dos itens da página.</typeparam>
    /// <param name="Items">Itens da página atual.</param>
    /// <param name="Page">Número da página atual, começando em 1.</param>
    /// <param name="PageSize">Quantidade de itens por página.</param>
    /// <param name="TotalCount">Total de itens em todas as páginas.</param>
    public sealed record PagedResponse<T>(
        IEnumerable<T> Items,
        int Page,
        int PageSize,
        int TotalCount)
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;

        /// <summary>
        /// Mapeia os itens da resposta paginada para um novo tipo, mantendo a mesma paginação e metadados.
        /// Usado para mapear entidades para DTOs ou vice-versa, sem perder as informações de paginação.
        /// </summary>
        /// <typeparam name="TResult">O tipo dos itens mapeados.</typeparam>
        /// <param name="map">A função usada para mapear cada item.</param>
        /// <returns>Resposta paginada com os itens mapeados e os mesmos metadados de paginação.</returns>
        public PagedResponse<TResult> Map<TResult>(Func<T, TResult> map) =>
            new([.. Items.Select(map)], Page, PageSize, TotalCount);

    }
}
