using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    /// <summary>
    /// Configura as tabelas do Identity para o Entity Framework Core, definindo o mapeamento correto.
    /// Necessário para manter o padrão de nomenclatura em snake_case.
    /// </summary>
    public sealed class IdentityTablesConfiguration : IEntityTypeConfiguration<IdentityUser<Guid>>,
        IEntityTypeConfiguration<IdentityUserClaim<Guid>>,
        IEntityTypeConfiguration<IdentityUserLogin<Guid>>,
        IEntityTypeConfiguration<IdentityUserRole<Guid>>,
        IEntityTypeConfiguration<IdentityUserToken<Guid>>,
        IEntityTypeConfiguration<IdentityRoleClaim<Guid>>,
        IEntityTypeConfiguration<IdentityRole<Guid>>
    {
        // O AppDbContext limita toda string a 200 por convenção. As colunas abaixo voltam ao tamanho
        // original do Identity, que não deve ser alterado pela convenção do domínio.
        private const int Max = -1;          // nvarchar(max)
        private const int IdentityKey = 450; // tamanho padrão das chaves string do Identity

        public void Configure(EntityTypeBuilder<IdentityUser<Guid>> builder)
        {
            builder.ToTable("asp_net_users");

            builder.Property(u => u.PasswordHash).HasMaxLength(Max);
            builder.Property(u => u.SecurityStamp).HasMaxLength(Max);
            builder.Property(u => u.ConcurrencyStamp).HasMaxLength(Max);
            builder.Property(u => u.PhoneNumber).HasMaxLength(Max);

            builder.HasIndex(u => u.NormalizedUserName).HasDatabaseName("user_name_index");
            builder.HasIndex(u => u.NormalizedEmail).HasDatabaseName("email_index");
        }

        public void Configure(EntityTypeBuilder<IdentityUserClaim<Guid>> builder)
        {
            builder.ToTable("asp_net_user_claims");

            builder.Property(c => c.ClaimType).HasMaxLength(Max);
            builder.Property(c => c.ClaimValue).HasMaxLength(Max);
        }

        public void Configure(EntityTypeBuilder<IdentityUserLogin<Guid>> builder)
        {
            builder.ToTable("asp_net_user_logins");

            builder.Property(l => l.LoginProvider).HasMaxLength(IdentityKey);
            builder.Property(l => l.ProviderKey).HasMaxLength(IdentityKey);
            builder.Property(l => l.ProviderDisplayName).HasMaxLength(Max);
        }

        public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
        {
            builder.ToTable("asp_net_user_roles");
        }


        public void Configure(EntityTypeBuilder<IdentityUserToken<Guid>> builder)
        {
            builder.ToTable("asp_net_user_tokens");

            builder.Property(t => t.LoginProvider).HasMaxLength(IdentityKey);
            builder.Property(t => t.Name).HasMaxLength(IdentityKey);
            builder.Property(t => t.Value).HasMaxLength(Max);
        }

        public void Configure(EntityTypeBuilder<IdentityRoleClaim<Guid>> builder)
        {
            builder.ToTable("asp_net_role_claims");

            builder.Property(c => c.ClaimType).HasMaxLength(Max);
            builder.Property(c => c.ClaimValue).HasMaxLength(Max);
        }

        public void Configure(EntityTypeBuilder<IdentityRole<Guid>> builder)
        {
            builder.ToTable("asp_net_roles");

            builder.Property(r => r.ConcurrencyStamp).HasMaxLength(Max);

            builder.HasIndex(r => r.NormalizedName).HasDatabaseName("role_name_index");
        }
    }
}