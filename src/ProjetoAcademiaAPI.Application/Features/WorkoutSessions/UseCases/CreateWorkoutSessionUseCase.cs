using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.PersonalRecords;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Mappings;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Requests;
using ProjetoAcademiaAPI.Application.Features.WorkoutSessions.Responses;
using ProjetoAcademiaAPI.Application.Interfaces;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WorkoutSessions.UseCases
{
    public sealed class CreateWorkoutSessionUseCase(
        IWorkoutSessionRepository sessions,
        IWorkoutRepository workouts,
        IExerciseRepository exercises,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<CreateWorkoutSessionRequest> validator
        )
    {
        public async Task<WorkoutSessionResponse> ExecuteAsync(CreateWorkoutSessionRequest request, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(request, ct);

            //Verifica se já existe uma sessão de treino para o mesmo cliente e treino, caso exista, retorna a sessão existente.
            var existing = await sessions.GetByClientIdAsync(request.ClientId, ct);
            if (existing is not null)
                return existing.ToResponse();

            //Ficha arquivada é aceita: o app pode enviar depois uma sessão feita offline.
            if (!await workouts.ExistsAsync(request.WorkoutId, ct))
                throw new NotFoundException(Messages.WorkoutNotFound);

            var session = WorkoutSession.Register(
                currentUser.UserId,
                request.ClientId,
                request.WorkoutId,
                request.StartedAt,
                request.FinishedAt,
                request.Observations);

            foreach (var set in request.Sets.OrderBy(s => s.CompletedAt))
            {
                var exercise = await exercises.GetByIdAsync(set.ExerciseId, ct)
                    ?? throw new NotFoundException(Messages.ExerciseNotFound);

                session.AddSet(
                    set.ExerciseId,
                    set.PlannedSetId,
                    set.SetType,
                    set.Weight!.Value,
                    set.WeightType!.Value,
                    set.Reps,
                    set.CompletedAt,
                    set.Observations);
            }

            //Recorde pessoal: busca o melhor do histórico de séries para cada exercício e tipo de série, e atualiza o recorde pessoal do cliente.
            var exerciseIds = session.Sets.Select(s => s.ExerciseId).Distinct();

            var bests = await sessions.GetBestSetsAsync(exerciseIds, ct);

            PersonalRecordCalculator.Apply(session, bests);


            sessions.Add(session);

            try
            {
                await unitOfWork.SaveChangesAsync(ct);
            }
            catch (ConflictException)
            {
                //Quando ocorreram dois envios simultâneos da mesma sessão de treino,
                //o segundo envio vai gerar um conflito de chave única no banco de dados.
                //Nesse caso, busca a sessão salva e retorna.
                var saved = await sessions.GetByClientIdAsync(request.ClientId, ct);
                if (saved is null)
                    throw;

                return saved.ToResponse();
            }

            return session.ToResponse(); //A resposta já devolve os PRs do dia
        }
    }
}
