using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Extensions
{
    internal static class UserOwnedConfigurationExtensions
    {
        public static void HasOwner<T>(this EntityTypeBuilder<T> builder) where T : class, IUserOwned
        {
            builder.HasOne<IdentityUser<Guid>>()
                .WithMany()
                .HasForeignKey(nameof(IUserOwned.UserId)) // por nome: evita lambda sobre a interface, que não é possível
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
