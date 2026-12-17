using ProjetoAcademiaAPI.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjetoAcademiaAPI.Domain.Entities
{
    public sealed class UserProfile : IUserOwned
    {
        public Guid UserId { get; private set; }
        public string? Name { get; private set; }
        public int? HeightCm { get; private set; }
        public int WeeklyCardioGoalMinutes { get; private set; } = 0;
        public int DefaultRestTimeSeconds { get; private set; } = 90;
        public string TimeZone { get; private set; } = "America/Sao_Paulo";

        private UserProfile() { }

        public UserProfile(Guid userId)
        {
            UserId = userId;
        }

        public void Update(string? name, int? heightCm, int weeklyCardioGoalMinutes, int defaultRestTimeSeconds, string timeZone)
        {
            // Vazio ou só espaços vira null: assim o app sabe que não há nome e usa a saudação sem ele.
            Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();

            if (Name is not null && Name.Length > FieldLenghts.Name)
            {
                throw new ArgumentException(Messages.UserProfileNameTooLong, nameof(name));
            }

            HeightCm = heightCm;

            if (weeklyCardioGoalMinutes < 0)
            {
                throw new ArgumentException(Messages.WeeklyCardioGoalMinutesCannotBeNegative, nameof(weeklyCardioGoalMinutes));
            }

            WeeklyCardioGoalMinutes = weeklyCardioGoalMinutes;

            if (defaultRestTimeSeconds < 0)
            {
                throw new ArgumentException(Messages.DefaultRestTimeSecondsCannotBeNegative, nameof(defaultRestTimeSeconds));
            }

            DefaultRestTimeSeconds = defaultRestTimeSeconds;
            
            if (string.IsNullOrWhiteSpace(timeZone))
            {
                throw new ArgumentException(Messages.TimeZoneCannotBeNullOrEmpty, nameof(timeZone));
            } else if (!TimeZoneInfo.TryFindSystemTimeZoneById(timeZone, out _))
            {
                throw new ArgumentException(String.Format(Messages.InvalidTimeZone(timeZone)), nameof(timeZone));
            }

            TimeZone = timeZone;
        }
    }
}
