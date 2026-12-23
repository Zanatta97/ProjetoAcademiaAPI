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
        /// <summary>
        /// Busca a sessão pelo ClientId gerado no app, com as séries. Usado na idempotência:
        /// um reenvio devolve o que já foi gravado.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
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
        Task<IReadOnlyDictionary<LoadKey, ExerciseBest>> GetBestSetsAsync(IEnumerable<long> exercisesIds, CancellationToken ct);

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

        /// <summary>
        /// Retorna a melhor série de cada sessão de treino para o exercício informado, considerando
        /// apenas as séries do tipo Working ou Drop concluídas dentro do período.
        /// A melhor série é a de maior carga; com a mesma carga, a de mais repetições; persistindo o
        /// empate, a de maior Id (a registrada por último).
        /// </summary>
        /// <remarks>
        /// O agrupamento é por sessão, não por dia: o dia depende do fuso do perfil, que o SQL Server
        /// não converte. Quem chama agrupa por data local quando houver mais de uma sessão no mesmo dia.
        /// </remarks>
        /// <param name="start">O início do período, inclusive, comparado com o término de cada série.</param>
        /// <param name="end">O fim do período, exclusivo.</param>
        /// <param name="exerciseId">O identificador do exercício.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>
        /// Uma série por sessão, em ordem cronológica de término, sem rastreamento. Lista vazia quando
        /// não há séries no período.
        /// </returns>
        Task<IReadOnlyList<SessionSet>> ListBestSetsByPeriodAndExerciseAsync(DateTimeOffset start, DateTimeOffset end, long? exerciseId, CancellationToken ct);

        /// <summary>
        /// Para cada exercício, as séries da última sessão deste treino em que ele apareceu.
        /// </summary>
        /// <param name="workoutId">O identificador do treino.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        Task<IReadOnlyList<SessionSet>> ListLastSetsByWorkoutAsync(long workoutId, CancellationToken ct);
    }
}
