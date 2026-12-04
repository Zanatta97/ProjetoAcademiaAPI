using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.CardioSessions.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.CardioSessions.Validators
{
    public sealed class CreateCardioSessionRequestValidator : AbstractValidator<CreateCardioSessionRequest>
    {
        public CreateCardioSessionRequestValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty().WithMessage(Messages.ValidationCardioSessionClientIdEmpty)
                .NotEqual(Guid.Empty).WithMessage(Messages.ValidationCardioSessionClientIdEmpty);

            RuleFor(x => x.StartedAt)
                .NotEmpty().WithMessage(Messages.ValidationCardioSessionStartedAtEmpty)
                .LessThanOrEqualTo(DateTimeOffset.Now).WithMessage(Messages.ValidationCardioSessionStartedAtFuture);

            RuleFor(x => x.FinishedAt)
                .NotEmpty().WithMessage(Messages.ValidationCardioSessionFinishedAtEmpty)
                .GreaterThanOrEqualTo(x => x.StartedAt).WithMessage(Messages.ValidationCardioSessionFinishedAtBeforeStartedAt)
                .LessThanOrEqualTo(DateTimeOffset.Now).WithMessage(Messages.ValidationCardioSessionFinishedAtFuture);
        }
    }
}
