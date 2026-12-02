using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Entities;
using ProjetoAcademiaAPI.Infra.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class CardioSessionConfiguration : IEntityTypeConfiguration<CardioSession>
    {
        public void Configure(EntityTypeBuilder<CardioSession> builder)
        {
            builder.HasOwner();

            // Idempotência
            builder.HasIndex(c => new { c.UserId, c.ClientId }).IsUnique();

            // Meta semanal de cardio soma por período.
            builder.HasIndex(c => new { c.UserId, c.StartedAt });
        }
    }
}
