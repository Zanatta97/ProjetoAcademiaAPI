using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Infra.Seed;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Exercise> builder)
        {
            builder.Property(e => e.Name)
                .HasMaxLength(FieldLenghts.Name)
                .UseCollation("Latin1_General_CI_AI");

            builder.Property(e => e.Observations)
                .HasMaxLength(FieldLenghts.Observations);

            builder.HasOne<IdentityUser<Guid>>()
               .WithMany()
               .HasForeignKey(e => e.UserId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(GlobalExercises.Data); // Adiciona os exercícios globais ao banco de dados durante a migração

        }
    }
}
