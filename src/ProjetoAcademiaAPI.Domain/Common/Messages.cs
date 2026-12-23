using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Common
{
    public static class Messages
    {
        #region DomainValidadion
        public const string WeeklyCardioGoalMinutesCannotBeNegative = "Meta de Cardio Semanal não pode ser negativa.";
        public const string DefaultRestTimeSecondsCannotBeNegative = "O tempo de descanso padrão não pode ser negativo.";
        public const string TimeZoneCannotBeNullOrEmpty = "O fuso horário não pode ser nulo ou vazio.";
        public static string InvalidTimeZone(string timeZone) => $"Fuso horário inválido: {timeZone}";
        public const string UpdateGlobalExerciseNotAllowed = "Não é permitido alterar um exercício padrão.";
        public const string MaxRepsCannotBeLessThanMinReps = "O número máximo de repetições não pode ser menor que o número mínimo de repetições.";
        public const string DropSetRequiresDropTargetReps = "Para um Drop Set, é necessário fornecer os valores de repetições para cada drop.";
        public const string RestTimeSecondsCannotBeNegative = "O tempo de descanso não pode ser negativo.";
        public const string StartTimeCannotBeAfterEndTime = "A data de início não pode ser posterior à data de término.";
        public const string WeightMustBeGreaterThanZero = "O peso informado deve ser maior que 0.";
        public const string WeightEntryNotFound = "Registro de Peso não encontrado.";
        public const string ExerciseNotFound = "Exercício não encontrado.";
        public const string WorkoutSessionNotFount = "Sessão de treino não encontrada.";
        public const string CardioSessionNotFound = "Sessão de cardio não encontrada.";
        public const string UserProfileNameTooLong = "O nome do perfil do usuário deve ter no máximo 100 caracteres.";
        #endregion

        #region FeaturesValidations

        #region Common
        // {MaxLength} é substituído pelo FluentValidation com o limite da regra MaximumLength.
        public const string ValidationObservationsTooLong = "As observações devem ter no máximo {MaxLength} caracteres.";
        #endregion

        #region Workout
        public const string ValidationWorkoutNameEmpty = "Informe o nome do treino.";
        public const string ValidationWorkoutNameLenght = "O nome do treino deve ter no máximo 100 caracteres.";
        public const string ValidationWorkoutExercisesEmpty = "Adicione ao menos 1 exercício ao treino.";
        public const string ValidationWorkoutDaysOfWeekInvalid = "Dias da Semana definidos inválidos.";
        public const string WorkoutNotFound = "Treino não encontrado.";
        #endregion

        #region WorkoutExercise
        public const string ValidationWorkoutExerciseRestZero = "O tempo de descanso deve ser maior que 0.";
        #endregion

        #region PlannedSet
        public const string ValidationPlannedSetsQuantityZero = "A quantidade de séries deve ser maior que 0.";
        public const string ValidationPlannedSetsRepsTargetMinZero = "O alvo de repetições mínimas deve ser maior que 0.";
        public const string ValidationPlannedSetsRepsTargetMaxRange = "O número de repetições máximas deve ser maior que o de repetições mínimas.";
        public const string ValidationPlannedSetsDropRepsEmpty = "Um drop-set precisa de ao menos 2 drops.";
        public const string ValidationPlannedSetsDropRepsZero = "As repetições de cada drop devem ser maiores que 0.";
        public const string ValidationPlannedSetTypeInvalid = "Tipo de Série definido inválido.";
        #endregion

        #region UserProfile
        public const string ValidationUserProfileUserIdEmpty = "O Id do usuário não pode ser vazio.";
        public const string ValidationUserProfileHeightReage = "A altura deve ser um valor cm(centímetros) entre 50 e 300.";
        public const string ValidationUserProfileTimeZoneInvalid = "Fuso horário informado inválido.";
        public const string UserProfileAlreadyExists = "Já existe um perfil para o usuário com o Id informado.";
        public const string UserProfileNotFound = "Perfil do usuário não encontrado.";
        public const string NoWeightEntriesFound = "Nenhum registro de Peso encontrado para o usuário.";
        public const string UserHeightNotSet = "A altura do usuário não está definida.";
        #endregion

        #region WeightEntry
        public const string ValidationWeightEntryDateEmpty = "A data da pesagem não pode ser vazia.";
        public const string ValidationWeightEntryDateFuture = "A data da pesagem não pode ser no futuro.";
        public const string ValidationWeightEntryWeightInvalid = "Valor informado no peso inválido.";
        #endregion

        #region Exercise
        public const string ValidationExerciseNameEmpty = "O nome do Exercício não pode ser vazio.";
        public const string ValidationExerciseNameLenght = "No nome do Exercício deve ter no máximo 100 caracteres.";
        public const string ValidationExerciseMuscleGroupInvalid = "O Grupo Muscular selecionado é inválido.";
        // {MaxLength} é substituído pelo FluentValidation com o limite da regra MaximumLength.
        public const string ValidationExerciseSearchTooLong = "A busca deve ter no máximo {MaxLength} caracteres.";
        #endregion

        #region WorkoutSession
        public const string ValidationWorkoutSessionClientIdEmpty = "O identificador da sessão gerado pelo app é obrigatório.";
        public const string ValidationWorkoutSessionWorkoutIdEmpty = "Informe o treino da sessão.";
        public const string ValidationWorkoutSessionStartedAtEmpty = "A data de início do treino é obrigatória.";
        public const string ValidationWorkoutSessionStartedAtFuture = "A data de início do treino não pode ser no futuro.";
        public const string ValidationWorkoutSessionFinishedAtEmpty = "A data de término do treino é obrigatória.";
        public const string ValidationWorkoutSessionFinishedAtBeforeStartedAt = "A data de término do treino não pode ser anterior à data de início.";
        public const string ValidationWorkoutSessionFinishedAtFuture = "A data de término do treino não pode ser no futuro.";
        public const string ValidationWorkoutSessionSetsEmpty = "Adicione ao menos 1 série à sessão de treino.";
        #endregion

        #region SessionSet
        public const string ValidationSessionSetNull = "A série informada não pode ser nula.";
        public const string ValidationSessionSetExerciseIdEmpty = "Informe o exercício da série.";
        public const string ValidationSessionSetPlannedSetIdInvalid = "A série planejada informada é inválida.";
        public const string ValidationSessionSetOrderZero = "A ordem da série deve ser maior que 0.";
        public const string ValidationSessionSetWeightNegative = "O peso da série não pode ser negativo.";
        public const string ValidationSessionSetWeightTooHigh = "O peso da série deve ser no máximo 9999,99.";
        public const string ValidationSessionSetWeightDecimals = "O peso da série deve ter no máximo 2 casas decimais.";
        public const string ValidationSessionSetRepsZero = "O número de repetições deve ser maior que 0.";
        public const string ValidationSessionSetCompletedAtEmpty = "A data de conclusão da série é obrigatória.";
        public const string ValidationSessionSetCompletedAtOutsideSession = "A série precisa ter sido concluída entre o início e o término do treino.";
        public const string ValidationSessionSetWeightEmpty = "Informe o peso da série.";
        public const string ValidationSessionSetWeightTypeInvalid = "Tipo de peso definido inválido.";
        #endregion

        #region CardioSession
        public const string ValidationCardioSessionClientIdEmpty = "O identificador da sessão gerado pelo app é obrigatório.";
        public const string ValidationCardioSessionStartedAtEmpty = "A data de início da sessão de cardio é obrigatória.";
        public const string ValidationCardioSessionStartedAtFuture = "A data de início da sessão de cardio não pode ser no futuro.";
        public const string ValidationCardioSessionFinishedAtEmpty = "A data de término da sessão de cardio é obrigatória.";
        public const string ValidationCardioSessionFinishedAtBeforeStartedAt = "A data de término da sessão de cardio não pode ser anterior à data de início.";
        public const string ValidationCardioSessionFinishedAtFuture = "A data de término da sessão de cardio não pode ser no futuro.";
        #endregion

        #region Dashboard
        public const string ValidationDashboardStartDateEmpty = "A data de início do dashboard é obrigatória.";
        public const string ValidationDashboardStartDateNotMonday = "A data de início do dashboard deve ser uma segunda-feira.";
        public const string ValidationDashboardEndDateEmpty = "A data de término do dashboard é obrigatória.";
        public const string ValidationDashboardEndDateBeforeStartDate = "A data de término do dashboard não pode ser anterior à data de início.";
        public const string ValidationDashboardEndDateNotSunday = "A data de término do dashboard deve ser um domingo.";
        #endregion

        #region ApiLog
        public const string ApiLogNotFound = "Log de requisição não encontrado.";
        public const string ValidationApiLogToNotAfterFrom = "A data final do período deve ser posterior à data inicial.";
        public const string ValidationApiLogStatusCodeInvalid = "O código de status deve estar entre 100 e 599.";
        // {MaxLength} é substituído pelo FluentValidation com o limite da regra MaximumLength.
        public const string ValidationApiLogPathTooLong = "O caminho deve ter no máximo {MaxLength} caracteres.";
        #endregion

        public const string IncludeArchivedExercisesCannotBeEmpty = "Informe se deseja incluir exercícios arquivados ou não.";

        #endregion FeaturesValidations

    }
}
