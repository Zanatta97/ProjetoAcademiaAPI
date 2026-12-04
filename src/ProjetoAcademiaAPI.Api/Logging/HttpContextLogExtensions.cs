using System.Diagnostics;

namespace ProjetoAcademiaAPI.Api.Logging
{
    internal static class HttpContextLogExtensions
    {
        public static string GetTraceId(this HttpContext context) =>
            Activity.Current?.Id ?? context.TraceIdentifier;

        private const string ExceptionKey = "ApiLog.Exception";

        public static void SetLoggedExcerption(this HttpContext context, Exception exception)
        {
            context.Items[ExceptionKey] = exception;
        }

        public static Exception? GetLoggedException(this HttpContext context)
        {
            return context.Items[ExceptionKey] as Exception;
        }
    }
}
