namespace BasicSchoolSystem.Application.Abstractions;

/// <summary>Creates or updates the database schema. Safe to run on every startup.</summary>
public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
