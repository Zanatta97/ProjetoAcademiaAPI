using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Infra.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class WorkoutSessionConfiguration : IEntityTypeConfiguration<WorkoutSession>
    {
        public void Configure(EntityTypeBuilder<WorkoutSession> builder)
        {
            builder.HasOwner();

            // Idempotência: o mesmo envio do app não grava duas vezes.
            builder.HasIndex(s => new { s.UserId, s.ClientId }).IsUnique();

            // Listagem paginada por data e dashboard semanal.
            builder.HasIndex(s => new { s.UserId, s.StartedAt });

            // Volume é soma de carga × reps da sessão inteira: passa fácil de 9.999,99.
            builder.Property(s => s.TotalVolumeKg).HasPrecision(10, 2);

            builder.Property(s => s.Observations).HasMaxLength(FieldLenghts.Observations);

            // A ficha é arquivada, nunca apagada.
            builder.HasOne<Workout>()
                .WithMany()
                .HasForeignKey(s => s.WorkoutId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Sets)
                .WithOne()
                .HasForeignKey(x => x.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(s => s.Sets)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
