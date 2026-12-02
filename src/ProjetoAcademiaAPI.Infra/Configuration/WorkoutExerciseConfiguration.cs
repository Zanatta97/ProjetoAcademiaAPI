using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class WorkoutExerciseConfiguration : IEntityTypeConfiguration<WorkoutExercise>
    {
        public void Configure(EntityTypeBuilder<WorkoutExercise> builder)
        {
            // UserId: coluna simples, sem FK. É cópia para o filtro global;
            // a integridade com o usuário vem pela raiz (Workout).

            builder.Property(e => e.Observations).HasMaxLength(FieldLenghts.Observations);

            // Exercício nunca é apagado, só arquivado.
            builder.HasOne(e => e.Exercise)
                .WithMany()
                .HasForeignKey(e => e.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.PlannedSets)
                .WithOne()
                .HasForeignKey(p => p.WorkoutExerciseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(e => e.PlannedSets)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}