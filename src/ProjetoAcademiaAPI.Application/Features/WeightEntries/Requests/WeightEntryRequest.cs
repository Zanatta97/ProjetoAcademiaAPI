using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.Requests
{
    public sealed record WeightEntryRequest(
        DateOnly EntryDate,
        decimal Weight);
}
