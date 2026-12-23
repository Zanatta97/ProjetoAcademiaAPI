using Microsoft.AspNetCore.Identity;
using ProjetoAcademiaAPI.Domain.Common;

namespace ProjetoAcademiaAPI.Infra.Identity
{
    /// <summary>
    /// Descrições dos erros do Identity em português.
    /// </summary>
    /// <remarks>O código de cada erro continua o do Identity: o app o usa como chave em <c>errors</c>.</remarks>
    public sealed class AppIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            Create(nameof(DefaultError), Messages.IdentityDefaultError);

        public override IdentityError ConcurrencyFailure() =>
            Create(nameof(ConcurrencyFailure), Messages.IdentityConcurrencyFailure);

        public override IdentityError PasswordMismatch() =>
            Create(nameof(PasswordMismatch), Messages.IdentityPasswordMismatch);

        public override IdentityError InvalidToken() =>
            Create(nameof(InvalidToken), Messages.IdentityInvalidToken);

        public override IdentityError RecoveryCodeRedemptionFailed() =>
            Create(nameof(RecoveryCodeRedemptionFailed), Messages.IdentityRecoveryCodeRedemptionFailed);

        public override IdentityError LoginAlreadyAssociated() =>
            Create(nameof(LoginAlreadyAssociated), Messages.IdentityLoginAlreadyAssociated);

        public override IdentityError InvalidUserName(string? userName) =>
            Create(nameof(InvalidUserName), Messages.IdentityInvalidUserName(userName));

        public override IdentityError InvalidEmail(string? email) =>
            Create(nameof(InvalidEmail), Messages.IdentityInvalidEmail(email));

        public override IdentityError DuplicateUserName(string userName) =>
            Create(nameof(DuplicateUserName), Messages.IdentityDuplicateUserName(userName));

        public override IdentityError DuplicateEmail(string email) =>
            Create(nameof(DuplicateEmail), Messages.IdentityDuplicateEmail(email));

        public override IdentityError InvalidRoleName(string? role) =>
            Create(nameof(InvalidRoleName), Messages.IdentityInvalidRoleName(role));

        public override IdentityError DuplicateRoleName(string role) =>
            Create(nameof(DuplicateRoleName), Messages.IdentityDuplicateRoleName(role));

        public override IdentityError UserAlreadyHasPassword() =>
            Create(nameof(UserAlreadyHasPassword), Messages.IdentityUserAlreadyHasPassword);

        public override IdentityError UserLockoutNotEnabled() =>
            Create(nameof(UserLockoutNotEnabled), Messages.IdentityUserLockoutNotEnabled);

        public override IdentityError UserAlreadyInRole(string role) =>
            Create(nameof(UserAlreadyInRole), Messages.IdentityUserAlreadyInRole(role));

        public override IdentityError UserNotInRole(string role) =>
            Create(nameof(UserNotInRole), Messages.IdentityUserNotInRole(role));

        public override IdentityError PasswordTooShort(int length) =>
            Create(nameof(PasswordTooShort), Messages.IdentityPasswordTooShort(length));

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Create(nameof(PasswordRequiresUniqueChars), Messages.IdentityPasswordRequiresUniqueChars(uniqueChars));

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Create(nameof(PasswordRequiresNonAlphanumeric), Messages.IdentityPasswordRequiresNonAlphanumeric);

        public override IdentityError PasswordRequiresDigit() =>
            Create(nameof(PasswordRequiresDigit), Messages.IdentityPasswordRequiresDigit);

        public override IdentityError PasswordRequiresLower() =>
            Create(nameof(PasswordRequiresLower), Messages.IdentityPasswordRequiresLower);

        public override IdentityError PasswordRequiresUpper() =>
            Create(nameof(PasswordRequiresUpper), Messages.IdentityPasswordRequiresUpper);

        private static IdentityError Create(string code, string description) =>
            new() { Code = code, Description = description };
    }
}
