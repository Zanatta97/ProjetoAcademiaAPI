using ProjetoAcademiaAPI.Application.Features.WeightEntries.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.WeightEntries.Mappings
{
    public static class WeightEntryMappings
    {
        public static WeightEntryResponse ToResponse(this WeightEntry weightEntry) => new(
            weightEntry.Id,
            weightEntry.UserId,
            weightEntry.EntryDate,
            weightEntry.WeightKg);

    }
}
