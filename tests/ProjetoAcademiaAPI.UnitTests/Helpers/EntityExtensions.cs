using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;

namespace ProjetoAcademiaAPI.UnitTests.Helpers
{
    /// <summary>
    /// Preenche por reflexão o que em produção só o EF Core preenche: a chave e a navegação.
    /// </summary>
    internal static class EntityExtensions
    {
        public static T WithId<T>(this T entity, long id) where T : EntityBase
        {
            typeof(EntityBase).GetProperty(nameof(EntityBase.Id))!.SetValue(entity, id);
            return entity;
        }

        public static WorkoutExercise WithExercise(this WorkoutExercise item, Exercise exercise)
        {
            typeof(WorkoutExercise).GetProperty(nameof(WorkoutExercise.Exercise))!.SetValue(item, exercise);
            return item;
        }
    }
}
