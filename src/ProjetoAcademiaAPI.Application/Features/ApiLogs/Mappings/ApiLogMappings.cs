using ProjetoAcademiaAPI.Application.Features.ApiLogs.Responses;
using ProjetoAcademiaAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoAcademiaAPI.Application.Features.ApiLogs.Mappings
{
    public static class ApiLogMappings
    {
        public static ApiLogSummaryResponse ToSummaryResponse(this ApiLog log)
        {
            return new ApiLogSummaryResponse(
                log.Id,
                log.TraceId,
                log.OccurredAt,
                log.Method,
                log.Path,
                log.QueryString,
                log.StatusCode,
                log.ElapsedMs,
                log.UserId,
                log.IsError);
        }

        public static ApiLogResponse ToResponse(this ApiLog log)
        {
            return new ApiLogResponse(
                log.Id,
                log.TraceId,
                log.OccurredAt,
                log.Method,
                log.Path,
                log.QueryString,
                log.StatusCode,
                log.ElapsedMs,
                log.UserId,
                log.RequestBody,
                log.ResponseBody,
                log.ExceptionMessage,
                log.StackTrace,
                log.IsError);
        }
    }
}
