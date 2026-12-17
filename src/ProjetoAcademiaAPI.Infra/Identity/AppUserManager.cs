using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjetoAcademiaAPI.Infra.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Infra.Identity
{
    /// <summary>
    /// UserManager que dá a role User a todo usuário novo, inclusive no /register do MapIdentityApi.
    /// </summary>
    public sealed class AppUserManager : UserManager<IdentityUser<Guid>>
    {
        private readonly AppDbContext _context;

        public AppUserManager(
            IUserStore<IdentityUser<Guid>> store,
            IOptions<IdentityOptions> optionsAccessor,
            IPasswordHasher<IdentityUser<Guid>> passwordHasher,
            IEnumerable<IUserValidator<IdentityUser<Guid>>> userValidators,
            IEnumerable<IPasswordValidator<IdentityUser<Guid>>> passwordValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            IServiceProvider services,
            ILogger<UserManager<IdentityUser<Guid>>> logger,
            AppDbContext context)
            : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators,
                   keyNormalizer, errors, services, logger)
        {
            _context = context;
        }

        public override async Task<IdentityResult> CreateAsync(IdentityUser<Guid> user)
        {
            // Usuário e role entram juntos ou nenhum entra. O EnableRetryOnFailure não aceita
            // transação aberta à mão: ela precisa rodar dentro da estratégia de execução.
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                var result = await base.CreateAsync(user);
                if (!result.Succeeded)
                    return result;

                result = await AddToRoleAsync(user, AppRoles.User);
                if (!result.Succeeded)
                    return result; // sem Commit: o Dispose desfaz a criação do usuário

                await transaction.CommitAsync();
                return result;
            });
        }
    }
}
