using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            // Nome com acento: fica Unicode (nvarchar).
            builder.Property(p => p.Name).HasMaxLength(FieldLenghts.Name);

            // Única entidade fora do EntityBase: a convenção não acha a chave sozinha.
            builder.HasKey(p => p.UserId);

            // 1:1 com o usuário: UserId é PK e FK ao mesmo tempo.
            builder.HasOne<IdentityUser<Guid>>()
                .WithOne()
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // IDs de fuso têm até ~32 caracteres, sempre ASCII.
            builder.Property(p => p.TimeZone)
                .HasMaxLength(64)
                .IsUnicode(false);
        }
    }
}
