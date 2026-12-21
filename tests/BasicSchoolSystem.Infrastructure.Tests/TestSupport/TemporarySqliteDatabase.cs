using BasicSchoolSystem.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;

namespace BasicSchoolSystem.Infrastructure.Tests.TestSupport;

/// <summary>A SQLite file in the temp folder, unique per test and deleted on dispose.</summary>
internal sealed class TemporarySqliteDatabase : IDisposable
{
    private readonly string _filePath;

    public TemporarySqliteDatabase()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"basic_school_system_test_{Guid.NewGuid():N}.db");
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = _filePath,
            ForeignKeys = true,
            Pooling = false,
        }.ToString();

        ConnectionFactory = new SqliteConnectionFactory(connectionString);
    }

    public IDbConnectionFactory ConnectionFactory { get; }

    /// <summary>Creates the schema with the production initializer.</summary>
    public async Task<TemporarySqliteDatabase> InitializeAsync()
    {
        await new SqlScriptDatabaseInitializer(ConnectionFactory).InitializeAsync();
        return this;
    }

    public void Dispose()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }
}
