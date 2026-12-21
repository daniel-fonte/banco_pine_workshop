using BasicSchoolSystem.Infrastructure.Persistence.Repositories;
using BasicSchoolSystem.Infrastructure.Tests.TestSupport;

namespace BasicSchoolSystem.Infrastructure.Tests.Persistence.Repositories;

[TestFixture]
[Category("CourseRepository.ExistsByNormalizedNameAsync")]
public class CourseRepositoryExistsByNormalizedNameTests
{
    private TemporarySqliteDatabase _database = null!;

    [SetUp]
    public async Task SetUp() => _database = await new TemporarySqliteDatabase().InitializeAsync();

    [TearDown]
    public void TearDown() => _database.Dispose();

    private CourseRepository CreateSut() => new(_database.ConnectionFactory);

    [Test]
    public async Task ExistsByNormalizedNameAsync_StoredCourse_ReturnsTrue()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));

        // Act
        var exists = await sut.ExistsByNormalizedNameAsync("ENSINO MEDIO");

        // Assert
        Assert.That(exists, Is.True);
    }

    [TestCase("ENSINO FUNDAMENTAL", Category = "CourseRepository.ExistsByNormalizedNameAsync")]
    [TestCase("ENSINO", Category = "CourseRepository.ExistsByNormalizedNameAsync")]
    [TestCase("Ensino Médio", Category = "CourseRepository.ExistsByNormalizedNameAsync")]
    public async Task ExistsByNormalizedNameAsync_OtherName_ReturnsFalse(string normalizedName)
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));

        // Act
        var exists = await sut.ExistsByNormalizedNameAsync(normalizedName);

        // Assert
        Assert.That(exists, Is.False);
    }

    [Test]
    public async Task ExistsByNormalizedNameAsync_EmptyTable_ReturnsFalse()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exists = await sut.ExistsByNormalizedNameAsync("ENSINO MEDIO");

        // Assert
        Assert.That(exists, Is.False);
    }
}
