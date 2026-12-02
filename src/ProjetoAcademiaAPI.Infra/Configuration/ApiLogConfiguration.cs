using Microsoft.EntityFrameworkCore;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Configuration
{
    public sealed class ApiLogConfiguration : IEntityTypeConfiguration<ApiLog>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ApiLog> builder)
        {
            // Sem FK para o usuário: o log sobrevive a ele e pode ser anônimo.

            // Os tamanhos vêm das constantes que o Truncate usa: coluna e truncamento nunca divergem.
            builder.Property(l => l.TraceId).HasMaxLength(ApiLog.MaxTraceIdLength).IsUnicode(false);
            builder.Property(l => l.Method).HasMaxLength(ApiLog.MaxMethodLength).IsUnicode(false);
            builder.Property(l => l.Path).HasMaxLength(ApiLog.MaxUrlLength);
            builder.Property(l => l.QueryString).HasMaxLength(ApiLog.MaxUrlLength);
            builder.Property(l => l.UserId).HasMaxLength(36).IsUnicode(false);   // Guid em texto

            // Texto grande, sem limite de propósito. -1 = nvarchar(max).
            // Sem estas linhas, a convenção global corta em 200.
            builder.Property(l => l.RequestBody).HasMaxLength(-1);
            builder.Property(l => l.ResponseBody).HasMaxLength(-1);
            builder.Property(l => l.ExceptionMessage).HasMaxLength(-1);
            builder.Property(l => l.StackTrace).HasMaxLength(-1);

            builder.HasIndex(l => l.OccurredAt);
        }
    }
}
