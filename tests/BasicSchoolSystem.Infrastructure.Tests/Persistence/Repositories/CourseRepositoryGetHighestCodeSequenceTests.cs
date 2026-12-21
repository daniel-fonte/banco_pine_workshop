using BasicSchoolSystem.Infrastructure.Persistence.Repositories;
using BasicSchoolSystem.Infrastructure.Tests.TestSupport;

namespace BasicSchoolSystem.Infrastructure.Tests.Persistence.Repositories;

[TestFixture]
[Category("CourseRepository.GetHighestCodeSequenceAsync")]
public class CourseRepositoryGetHighestCodeSequenceTests
{
    private TemporarySqliteDatabase _database = null!;

    [SetUp]
    public async Task SetUp() => _database = await new TemporarySqliteDatabase().InitializeAsync();

    [TearDown]
    public void TearDown() => _database.Dispose();

    private CourseRepository CreateSut() => new(_database.ConnectionFactory);

    [Test]
    public async Task GetHighestCodeSequenceAsync_EmptyTable_ReturnsNull()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var highestSequence = await sut.GetHighestCodeSequenceAsync("EM2026");

        // Assert
        Assert.That(highestSequence, Is.Null);
    }

    [Test]
    public async Task GetHighestCodeSequenceAsync_OnlyBaseCodeUsed_ReturnsOne()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));

        // Act
        var highestSequence = await sut.GetHighestCodeSequenceAsync("EM2026");

        // Assert
        Assert.That(highestSequence, Is.EqualTo(1));
    }

    [Test]
    public async Task GetHighestCodeSequenceAsync_BaseAndSecondCodeUsed_ReturnsTwo()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));
        await sut.AddAsync(CourseBuilder.Build("Engenharia Mecânica", sequence: 2));

        // Act
        var highestSequence = await sut.GetHighestCodeSequenceAsync("EM2026");

        // Assert
        Assert.That(highestSequence, Is.EqualTo(2));
    }

    [Test]
    public async Task GetHighestCodeSequenceAsync_SuffixesAboveNine_ComparesNumerically()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));
        await sut.AddAsync(CourseBuilder.Build("Engenharia Mecânica", sequence: 9));
        await sut.AddAsync(CourseBuilder.Build("Educação Musical", sequence: 10));

        // Act
        var highestSequence = await sut.GetHighestCodeSequenceAsync("EM2026");

        // Assert
        Assert.That(highestSequence, Is.EqualTo(10));
    }

    [Test]
    public async Task GetHighestCodeSequenceAsync_OnlySimilarPrefixUsed_ReturnsNull()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Educação Musical Especial"));
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio Especial", sequence: 2));

        // Act
        var highestSequence = await sut.GetHighestCodeSequenceAsync("EM2026");

        // Assert
        Assert.That(highestSequence, Is.Null);
    }

    [Test]
    public async Task GetHighestCodeSequenceAsync_SimilarPrefixWithHigherSuffix_IsIgnored()
    {
        // Arrange
        var sut = CreateSut();
        await sut.AddAsync(CourseBuilder.Build("Ensino Médio"));
        await sut.AddAsync(CourseBuilder.Build("Educação Musical Especial", sequence: 5));

        // Act
        var highestSequence = await sut.GetHighestCodeSequenceAsync("EM2026");

        // Assert
        Assert.That(highestSequence, Is.EqualTo(1));
    }
}
