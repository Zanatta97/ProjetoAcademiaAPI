using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.Responses
{
    public sealed record WeightEntryResponse(
        Guid UserId,
        DateOnly EntryDate,
        decimal Weight);
}
