using BasicSchoolSystem.Infrastructure.Persistence;
using BasicSchoolSystem.Infrastructure.Tests.TestSupport;
using Dapper;

namespace BasicSchoolSystem.Infrastructure.Tests.Persistence;

[TestFixture]
[Category("SqlScriptDatabaseInitializer.InitializeAsync")]
public class SqlScriptDatabaseInitializerTests
{
    private TemporarySqliteDatabase _database = null!;

    [SetUp]
    public void SetUp() => _database = new TemporarySqliteDatabase();

    [TearDown]
    public void TearDown() => _database.Dispose();

    private SqlScriptDatabaseInitializer CreateSut() => new(_database.ConnectionFactory);

    private async Task<T> QuerySingleAsync<T>(string sql, object? parameters = null)
    {
        await using var connection = await _database.ConnectionFactory.CreateOpenConnectionAsync();
        return await connection.QuerySingleAsync<T>(sql, parameters);
    }

    private async Task<List<(long Id, string Name)>> QueryLookupRowsAsync(string table)
    {
        await using var connection = await _database.ConnectionFactory.CreateOpenConnectionAsync();
        var rows = await connection.QueryAsync<(long Id, string Name)>($"SELECT id, name FROM {table} ORDER BY id");
        return rows.ToList();
    }

    [TestCase("education_level", Category = "SqlScriptDatabaseInitializer.InitializeAsync")]
    [TestCase("period_type", Category = "SqlScriptDatabaseInitializer.InitializeAsync")]
    [TestCase("course", Category = "SqlScriptDatabaseInitializer.InitializeAsync")]
    public async Task InitializeAsync_EmptyDatabase_CreatesTable(string tableName)
    {
        // Arrange
        var sut = CreateSut();

        // Act
        await sut.InitializeAsync();

        // Assert
        var tableCount = await QuerySingleAsync<long>(
            "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @TableName",
            new { TableName = tableName });
        Assert.That(tableCount, Is.EqualTo(1));
    }

    [Test]
    public async Task InitializeAsync_EmptyDatabase_SeedsEducationLevels()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        await sut.InitializeAsync();

        // Assert
        var rows = await QueryLookupRowsAsync("education_level");
        Assert.That(rows, Is.EqualTo(new List<(long, string)>
        {
            (1, "Fundamental"), (2, "Médio"), (3, "Técnico"), (4, "Superior"),
        }));
    }

    [Test]
    public async Task InitializeAsync_EmptyDatabase_SeedsPeriodTypes()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        await sut.InitializeAsync();

        // Assert
        var rows = await QueryLookupRowsAsync("period_type");
        Assert.That(rows, Is.EqualTo(new List<(long, string)> { (1, "Year"), (2, "Semester") }));
    }

    [Test]
    public async Task InitializeAsync_RunTwice_DoesNotThrow()
    {
        // Arrange
        var sut = CreateSut();
        await sut.InitializeAsync();

        // Act
        async Task Act() => await sut.InitializeAsync();

        // Assert
        Assert.That(Act, Throws.Nothing);
    }

    [Test]
    public async Task InitializeAsync_RunTwice_DoesNotDuplicateSeeds()
    {
        // Arrange
        var sut = CreateSut();
        await sut.InitializeAsync();

        // Act
        await sut.InitializeAsync();

        // Assert
        var educationLevelCount = await QuerySingleAsync<long>("SELECT COUNT(*) FROM education_level");
        Assert.That(educationLevelCount, Is.EqualTo(4));
    }
}
