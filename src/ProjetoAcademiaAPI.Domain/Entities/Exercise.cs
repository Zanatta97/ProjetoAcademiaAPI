using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Enums;
using ProjetoAcademiaAPI.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Entities
{
    public sealed class Exercise : EntityBase
    {
        public Guid? UserId { get; private set; }
        public string Name { get; private set; } = null!;
        public MuscleGroup MuscleGroup { get; private set; }
        public bool IsArchived { get; private set; }
        public string? Observations { get; private set; } = null;
        public bool IsGlobal => UserId == null;

        private Exercise() { }

        public Exercise(Guid? userId, string name, MuscleGroup muscleGroup, string? observations)
        {
            UserId = userId;  
            Name = name;
            MuscleGroup = muscleGroup;
            Observations = observations;
            IsArchived = false;
        }

        public void Update(string name, MuscleGroup muscleGroup, string? observations)
        {
            if (IsGlobal)
            {
                throw new DomainException(Messages.UpdateGlobalExerciseNotAllowed);
            }

            Name = name;
            MuscleGroup = muscleGroup;
            Observations = observations;
        }

        public void Archive()
        {
            if (IsGlobal)
            {
                throw new DomainException(Messages.UpdateGlobalExerciseNotAllowed);
            }
            
            IsArchived = true;
        }

        public void Unarchive()
        {
            IsArchived = false;
        }

    }
}
