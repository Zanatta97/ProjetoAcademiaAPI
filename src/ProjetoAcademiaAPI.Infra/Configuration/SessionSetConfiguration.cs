using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class SessionSetConfiguration : IEntityTypeConfiguration<SessionSet>
    {
        public void Configure(EntityTypeBuilder<SessionSet> builder)
        {
            // UserId: coluna simples, sem FK (cópia para o filtro global).
            // PlannedSetId: coluna simples, sem HasOne. O Planejamento pede sem FK,
            // para remontar a ficha não quebrar o histórico.
            // WeightKg (decimal(6,2)) e SetType (texto) vêm da convenção.

            // Histórico do exercício e cálculo de PR (GetBestSetsAsync).
            builder.HasIndex(s => new { s.UserId, s.ExerciseId });

            builder.HasOne<Exercise>()
                .WithMany()
                .HasForeignKey(s => s.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(s => s.Observations).HasMaxLength(FieldLenghts.Observations);
        }
    }
}
