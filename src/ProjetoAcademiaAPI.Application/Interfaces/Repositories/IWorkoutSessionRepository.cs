using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.PersonalRecords;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Interfaces.Repositories
{
    public interface IWorkoutSessionRepository : IRepository<WorkoutSession>
    {
        public Task<WorkoutSession?> GetByClientIdAsync(Guid clientId, CancellationToken ct);

        /// <summary>
        /// Lista paginada das sessões de treino com as séries, da mais recente para a mais antiga, sem rastreamento.
        /// </summary>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">Token de cancelamento</param>
        public Task<PagedResponse<WorkoutSession>> ListAsync(PaginationParameters paging, CancellationToken ct);

        /// <summary>
        /// Retorna a melhor série de cada exercício, escolhida por peso e depois repetições.
        /// Retorna um dicionário vazio quando não há identificadores de exercícios fornecidos.
        /// </summary>
        /// <param name="exercisesIds">Os identificadores dos exercícios para os quais buscar as melhores séries.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>Apenas as melhores séries de cada exercício, entre as séries do tipo Working ou Drop.</returns>
        Task<IReadOnlyDictionary<long, ExerciseBest>> GetBestSetsAsync(IEnumerable<long> exercisesIds, CancellationToken ct);

        /// <summary>
        /// Retorna as sessões de treino que começaram entre as datas e horas especificadas, incluindo suas séries. 
        /// As séries são incluídas porque a response as devolve.
        /// </summary>
        /// <param name="start">A data e hora de início do período.</param>
        /// <param name="end">A data e hora de fim do período.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        Task<IEnumerable<WorkoutSession>> GetByPeriodAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct);

        /// <summary>
        /// Calcula o volume total das sessões de treino iniciadas dentro do período especificado.
        /// </summary>
        /// <param name="start">O início do período, inclusive.</param>
        /// <param name="end">O fim do período.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        Task<decimal> SumVolumeByPeriodAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct);
    }
}
