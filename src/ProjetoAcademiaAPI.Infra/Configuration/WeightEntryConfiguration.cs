using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Infra.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class WeightEntryConfiguration : IEntityTypeConfiguration<WeightEntry>
    {
        public void Configure(EntityTypeBuilder<WeightEntry> builder)
        {
            builder.HasOwner();

            // Um registro de peso por dia. O SaveChangesAsync já converte a violação em ConflictException (409).
            // Se puder haver mais de um por dia, tire o IsUnique.
            builder.HasIndex(w => new { w.UserId, w.EntryDate }).IsUnique();

            // EntryDate (DateOnly → date) e Weight (decimal(6,2)) vêm da convenção.
        }
    }
}
