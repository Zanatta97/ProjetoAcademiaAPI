using ProjetoAcademiaAPI.Application.Features.Workouts.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.Workouts.Mappings
{
    public static class LastPerformanceMappings
    {
        public static IReadOnlyList<LastPerformanceResponse> ToLastPerformance(this IEnumerable<SessionSet> sets) =>
            [..sets
                .GroupBy(s => s.ExerciseId)
                .Select(exercise => new LastPerformanceResponse(
                    exercise.Key,
                    [..exercise
                        .GroupBy(s => s.SetType)
                        .SelectMany(type => type
                            .OrderBy(s => s.Order)
                            .Select((s, index) => new LastSetResponse(
                                s.SetType,
                                index + 1,
                                s.Weight,
                                s.WeightType,
                                s.Reps,
                                s.Observations)
                            )
                        )
                    ])
                )
            ];
    }
}
