using BasicSchoolSystem.Application.Abstractions;
using BasicSchoolSystem.Domain.Repositories;
using BasicSchoolSystem.Infrastructure.Persistence;
using BasicSchoolSystem.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BasicSchoolSystem.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "DefaultConnection";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' was not found.");

        services.AddSingleton<IDbConnectionFactory>(new SqliteConnectionFactory(connectionString));
        services.AddSingleton<IDatabaseInitializer, SqlScriptDatabaseInitializer>();
        services.AddSingleton<ICourseRepository, CourseRepository>();

        return services;
    }
}
