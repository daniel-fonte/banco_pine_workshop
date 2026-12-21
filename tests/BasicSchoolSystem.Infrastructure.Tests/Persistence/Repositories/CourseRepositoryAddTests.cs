using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Infrastructure.Persistence.Repositories;
using BasicSchoolSystem.Infrastructure.Tests.TestSupport;
using Dapper;

namespace BasicSchoolSystem.Infrastructure.Tests.Persistence.Repositories;

[TestFixture]
[Category("CourseRepository.AddAsync")]
public class CourseRepositoryAddTests
{
    private TemporarySqliteDatabase _database = null!;

    [SetUp]
    public async Task SetUp() => _database = await new TemporarySqliteDatabase().InitializeAsync();

    [TearDown]
    public void TearDown() => _database.Dispose();

    private CourseRepository CreateSut() => new(_database.ConnectionFactory);

    private async Task<long> CountCoursesAsync()
    {
        await using var connection = await _database.ConnectionFactory.CreateOpenConnectionAsync();
        return await connection.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM course");
    }

    [Test]
    public async Task AddAsync_FirstCourse_ReturnsNewId()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var courseId = await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));

        // Assert
        Assert.That(courseId, Is.EqualTo(1));
    }

    [Test]
    public async Task AddAsync_SecondCourse_ReturnsNextId()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));

        // Act
        var courseId = await sut.AddAsync(CourseBuilder.Build("Administração"));

        // Assert
        Assert.That(courseId, Is.EqualTo(2));
    }

    [Test]
    public async Task AddAsync_NewCourse_StoresAllColumns()
    {
        // Arrange
        var sut = CreateSut();
        var course = CourseBuilder.Build("  Ensino Médio  ", description: "Three years");

        // Act
        var courseId = await sut.AddAsync(course);

        // Assert
        await using var connection = await _database.ConnectionFactory.CreateOpenConnectionAsync();
        var storedRow = await connection.QuerySingleAsync<string>(
            """
            SELECT code || '|' || name || '|' || normalized_name || '|' || education_level_id || '|'
                || duration_in_periods || '|' || period_type_id || '|' || description || '|'
                || is_active || '|' || created_at
            FROM course WHERE id = @CourseId
            """,
            new { CourseId = courseId });
        Assert.That(storedRow, Is.EqualTo(
            "EM2026|Ensino Médio|ENSINO MEDIO|2|3|1|Three years|1|2026-03-15T10:30:00.0000000+00:00"));
    }

    [Test]
    public async Task AddAsync_CourseWithoutDescription_StoresNullDescription()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var courseId = await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));

        // Assert
        await using var connection = await _database.ConnectionFactory.CreateOpenConnectionAsync();
        var isDescriptionNull = await connection.ExecuteScalarAsync<bool>(
            "SELECT description IS NULL FROM course WHERE id = @CourseId", new { CourseId = courseId });
        Assert.That(isDescriptionNull, Is.True);
    }

    [Test]
    public async Task AddAsync_DuplicateNormalizedName_ThrowsDuplicateCourse()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));
        var sameNameWithOtherCode = CourseBuilder.Build("ENSINO MEDIO", sequence: 2);

        // Act
        async Task Act() => await sut.AddAsync(sameNameWithOtherCode);

        // Assert
        Assert.That(Act, Throws.TypeOf<DuplicateCourseException>());
    }

    [Test]
    public async Task AddAsync_DuplicateCode_ThrowsDuplicateCourse()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));
        var otherNameWithSameCode = CourseBuilder.Build("Engenharia Mecânica");

        // Act
        async Task Act() => await sut.AddAsync(otherNameWithSameCode);

        // Assert
        Assert.That(Act, Throws.TypeOf<DuplicateCourseException>());
    }

    [Test]
    public async Task AddAsync_DuplicateNormalizedName_DoesNotStoreSecondCourse()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));
        Assert.That(
            () => sut.AddAsync(CourseBuilder.Build("ENSINO MEDIO", sequence: 2)),
            Throws.TypeOf<DuplicateCourseException>());

        // Act
        var courseCount = await CountCoursesAsync();

        // Assert
        Assert.That(courseCount, Is.EqualTo(1));
    }
}
