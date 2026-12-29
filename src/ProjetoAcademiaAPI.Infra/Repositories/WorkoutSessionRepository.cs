using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Application.Common;
using ProjetoAcademiaAPI.Application.Features.PersonalRecords;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Infra.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Repositories
{
    public class WorkoutSessionRepository : Repository<WorkoutSession>, IWorkoutSessionRepository
    {
        public WorkoutSessionRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Retorna uma consulta IQueryable de sessões de treino com suas séries incluídas.
        /// A ordem das séries fica no mapping (WorkoutSessionMappings ordena por Order).
        /// </summary>
        /// <returns>Uma consulta IQueryable de sessões de treino com suas séries incluídas.</returns>
        private IQueryable<WorkoutSession> WithSets()
        {
            return _context.Set<WorkoutSession>()
                .Include(s => s.Sets);
        }

        /// <summary>
        /// Retorna a sessão de treino com o identificador especificado,
        /// incluindo suas séries. Se não for encontrada, retorna <see langword="null"/>.
        /// </summary>
        /// <param name="id">O ID da sessão de treino a ser recuperada.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A sessão de treino com o identificador especificados</returns>
        public override async Task<WorkoutSession?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await WithSets()
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        /// <summary>
        /// Retorna a sessão de treino com o identificador especificado,
        /// incluindo suas séries, sem rastreamento de alterações.
        /// </summary>
        /// <param name="id">O ID da sessão de treino a ser recuperada.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A sessão de treino com o identificador especificado,
        /// ou <c>null</c> se nenhuma sessão correspondente for encontrada.</returns>
        public override async Task<WorkoutSession?> GetByIdReadOnlyAsync(long id, CancellationToken ct)
        {
            return await WithSets().AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        /// <summary>
        /// Retorna a melhor série de cada exercício, escolhida por peso e depois repetições.
        /// Retorna um dicionário vazio quando não há identificadores de exercícios fornecidos.
        /// </summary>
        /// <param name="exercisesIds">Os identificadores dos exercícios para os quais buscar as melhores séries.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>Apenas as melhores séries de cada exercício, entre as séries do tipo Working ou Drop.</returns>
        public async Task<IReadOnlyDictionary<LoadKey, ExerciseBest>> GetBestSetsAsync(IEnumerable<long> exercisesIds, CancellationToken ct)
        {
            var ids = exercisesIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new Dictionary<LoadKey, ExerciseBest>();
            }

            var bests = await _context.Set<SessionSet>()
                .AsNoTracking()
                .Where(s => ids.Contains(s.ExerciseId) && (s.SetType == SetType.Working || s.SetType == SetType.Drop))
                .GroupBy(s => new { s.ExerciseId, s.WeightType })
                .Select(g => g
                    .OrderByDescending(s => s.Weight)
                    .ThenByDescending(s => s.Reps)
                    .First())
                .ToListAsync(ct);

            // O banco traz a melhor por unidade; aqui kg e lb se juntam.
            return bests
                .GroupBy(LoadKey.From)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(s => s.ComparableLoad)
                          .ThenByDescending(s => s.Reps)
                          .Select(s => new ExerciseBest(s.ExerciseId, s.ComparableLoad, s.Reps))
                          .First());
        }

        /// <summary>
        /// Busca a sessão pelo ClientId gerado no app, com as séries. Usado na idempotência:
        /// um reenvio devolve o que já foi gravado.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<WorkoutSession?> GetByClientIdAsync(Guid clientId, CancellationToken ct)
        {
            return await WithSets().AsNoTracking()
                .FirstOrDefaultAsync(s => s.ClientId == clientId, ct);
        }

        /// <summary>
        /// Lista paginada das sessões de treino com as séries, da mais recente para a mais antiga
        /// (início, desempatado pelo Id). As séries são incluídas porque a response as devolve.
        /// </summary>
        /// <param name="paging">Página e tamanho da página.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        /// <returns>A página solicitada, sem rastreamento.</returns>
        public async Task<PagedResponse<WorkoutSession>> ListAsync(PaginationParameters paging, CancellationToken ct)
        {
            return await WithSets()
                .AsNoTracking()
                .OrderByDescending(s => s.StartedAt)
                .ThenByDescending(s => s.Id)
                .ToPagedResponseAsync(paging, ct);
        }

        /// <summary>
        /// Retorna as sessões de treino que começaram entre as datas e horas especificadas, incluindo suas séries. 
        /// As séries são incluídas porque a response as devolve.
        /// </summary>
        /// <param name="start">A data e hora de início do período.</param>
        /// <param name="end">A data e hora de fim do período.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        public async Task<IEnumerable<WorkoutSession>> GetByPeriodAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
        {
            return await WithSets()
                .AsNoTracking()
                .Where(s => s.StartedAt >= start && s.StartedAt < end)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Calcula o volume total das sessões de treino iniciadas dentro do período especificado.
        /// </summary>
        /// <param name="start">O início do período, inclusive.</param>
        /// <param name="end">O fim do período.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        public async Task<decimal> SumVolumeByPeriodAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
        {
            return await _context.Set<WorkoutSession>()
                .Where(s => s.StartedAt >= start && s.StartedAt < end)
                .SumAsync(s => s.TotalVolumeKg, ct);
        }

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
        public async Task<IReadOnlyList<SessionSet>> ListBestSetsByPeriodAndExerciseAsync(DateTimeOffset start, DateTimeOffset end, long? exerciseId, CancellationToken ct)
        {
            var query = _context.Set<SessionSet>()
                .AsNoTracking()
                .Where(s => s.CompletedAt >= start
                       && s.CompletedAt < end
                       && (s.SetType == SetType.Working || s.SetType == SetType.Drop));

            if (exerciseId is not null)
            {
                query = query.Where(s => s.ExerciseId == exerciseId);
            }

            return await query
                .GroupBy(s => new { s.ExerciseId, s.WorkoutSessionId, s.WeightType })
                .Select(g => g
                    .OrderByDescending(s => s.Weight)
                    .ThenByDescending(s => s.Reps)
                    .ThenByDescending(s => s.Id)
                    .First())
                .OrderBy(s => s.CompletedAt)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Para cada exercício, as séries da última sessão deste treino em que ele apareceu.
        /// </summary>
        /// <param name="workoutId">O identificador do treino.</param>
        /// <param name="ct">O token usado para cancelar a operação assíncrona.</param>
        public async Task<IReadOnlyList<SessionSet>> ListLastSetsByWorkoutAsync(long workoutId, CancellationToken ct)
        {
            // Ponto de partida: só as sessões deste treino.
            // Não vai ao banco ainda; é um pedaço de consulta reaproveitado duas vezes abaixo.
            var sessions = _context.Set<WorkoutSession>().Where(s => s.WorkoutId == workoutId);

            var query =
                // Percorre cada série realizada (o filtro global já limita ao usuário logado).
                from set in _context.Set<SessionSet>()

                // Junta a série com a sessão dela, para ter acesso ao StartedAt.
                // Como "sessions" só tem este treino, séries de outros treinos caem fora aqui.
                join session in sessions on set.WorkoutSessionId equals session.Id

                // Mantém a série só se NÃO existir (!Any) outra sessão "later" deste treino que...
                where !sessions.Any(later =>

                    // ...tenha começado depois da sessão desta série...
                    (later.StartedAt > session.StartedAt

                        // ...ou, se começaram no mesmo instante, tenha Id maior (desempate)...
                        || (later.StartedAt == session.StartedAt && later.Id > session.Id))

                    // ...E que também tenha alguma série deste mesmo exercício.
                    && later.Sets.Any(x => x.ExerciseId == set.ExerciseId))

                // Agrupa visualmente por exercício e, dentro dele, na ordem de execução.
                orderby set.ExerciseId, set.Order

                // Devolve a série inteira; a sessão só serviu para comparar as datas.
                select set;

            // Só aqui a consulta vira SQL e é executada.
            return await query.AsNoTracking().ToListAsync(ct);
        }
    }
}
