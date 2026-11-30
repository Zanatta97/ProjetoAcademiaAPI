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
        public const string ExerciseNotFount = "Exercício não encontrado.";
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
        #endregion

        #region WorkoutExercise
        public const string ValidationWorkoutExerciseRestZero = "O tempo de descanso deve ser maior que 0.";
        #endregion

        #region PlannedSet
        public const string ValidationPlannedSetsQuantityZero = "A quantidade de repetições deve ser maior que 0.";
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
        #endregion

        //FeaturesValidations
        #endregion

    }
}
