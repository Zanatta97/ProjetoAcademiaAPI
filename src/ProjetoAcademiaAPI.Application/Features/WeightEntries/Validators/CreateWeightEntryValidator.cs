using FluentValidation;
using ProjetoAcademiaAPI.Application.Features.WeightEntries.Requests;
using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.Validators
{
    public sealed class CreateWeightEntryValidator : AbstractValidator<WeightEntryRequest>
    {
        public CreateWeightEntryValidator()
        {
            RuleFor(x => x.Weight)
                .GreaterThan(0).WithMessage(Messages.ValidationWeightEntryWeightInvalid)
                .LessThanOrEqualTo(500).WithMessage(Messages.ValidationWeightEntryWeightInvalid);

            RuleFor(x => x.EntryDate)
                .NotEmpty().WithMessage(Messages.ValidationWeightEntryDateEmpty)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
                .WithMessage(Messages.ValidationWeightEntryDateFuture);
        }
    }
}
