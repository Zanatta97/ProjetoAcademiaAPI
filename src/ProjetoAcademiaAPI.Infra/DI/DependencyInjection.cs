using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAcademiaAPI.Application.Interfaces.Repositories;
using ProjetoAcademiaAPI.Infra.Context;
using ProjetoAcademiaAPI.Infra.Context.Errors;
using ProjetoAcademiaAPI.Infra.Repositories;

namespace ProjetoAcademiaAPI.Infra.DI
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registra o banco de dados da aplicação com SQL Server, com snake_case
        /// e configuração de retry em caso de falha de conexão.
        /// </summary>
        /// <param name="services">A coleção de serviços a ser configurada.</param>
        /// <param name="configuration">A configuração da aplicação contendo a string de conexão com o banco de dados.</param>
        /// <returns>The configured service collection.</returns>
        public static IServiceCollection AddInfra(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options => options
            .UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.EnableRetryOnFailure(
                    maxRetryCount: 10,
                    maxRetryDelay: TimeSpan.FromSeconds(15),
                    errorNumbersToAdd: null))
            .UseSnakeCaseNamingConvention());

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDbErrorClassifier, SqlServerDbErrorClassifier>();
            services.AddScoped<IApiLogRepository, ApiLogRepository>();
            services.AddScoped<ICardioSessionRepository, CardioSessionRepository>();
            services.AddScoped<IExerciseRepository, ExerciseRepository>();
            services.AddScoped<IUserProfileRepository, UserProfileRepository>();
            services.AddScoped<IWeightEntryRepository, WeightEntryRepository>();
            services.AddScoped<IWorkoutRepository, WorkoutRepository>();
            services.AddScoped<IWorkoutSessionRepository, WorkoutSessionRepository>();

            return services;
        }
    }
}
