using Microsoft.AspNetCore.Identity;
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
    public sealed class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
    {
        public void Configure(EntityTypeBuilder<Workout> builder)
        {
            builder.HasOwner();

            builder.Property(w => w.Name).HasMaxLength(FieldLenghts.Name);
            builder.Property(w => w.Observations).HasMaxLength(FieldLenghts.Observations);
            // DaysOfWeek: texto vem da convenção (depois de corrigir o DayOfWeek).

            // A raiz configura a relação com os filhos. A configuration do filho não repete.
            builder.HasMany(w => w.Exercises)
                .WithOne()
                .HasForeignKey(e => e.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);

            // A coleção pública é só leitura: o EF grava pelo campo _exercises.
            builder.Navigation(w => w.Exercises)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
