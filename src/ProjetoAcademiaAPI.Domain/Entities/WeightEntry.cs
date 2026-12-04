using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Entities
{
    public class WeightEntry : EntityBase, IUserOwned
    {
        public Guid UserId { get; internal set; }
        public DateOnly EntryDate { get; internal set; }
        public decimal WeightKg { get; internal set; }

        private WeightEntry() { }

        public WeightEntry(Guid userId, DateOnly entryDate, decimal weight)
        {
            if (weight <= 0)
                throw new ArgumentException(Messages.WeightMustBeGreaterThanZero);

            UserId = userId;
            EntryDate = entryDate;
            WeightKg = weight;
        }
    }
}
