using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.ApiLogs.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Validators
{
    public sealed class ListApiLogsRequestValidator : AbstractValidator<ListApiLogsRequest>
    {
        public ListApiLogsRequestValidator()
        {
            // O período é semiaberto [From, To): To igual a From devolveria sempre uma lista vazia.
            RuleFor(x => x.To)
                .GreaterThan(x => x.From)
                .WithMessage(Messages.ValidationApiLogToNotAfterFrom)
                .When(x => x.From is not null && x.To is not null);

            RuleFor(x => x.StatusCode)
                .InclusiveBetween(100, 599)
                .WithMessage(Messages.ValidationApiLogStatusCodeInvalid)
                .When(x => x.StatusCode is not null);

            // O Path gravado é truncado em MaxUrlLength: um prefixo maior nunca encontraria nada.
            RuleFor(x => x.Path)
                .MaximumLength(ApiLog.MaxUrlLength)
                .WithMessage(Messages.ValidationApiLogPathTooLong);
        }
    }
}
