using BasicSchoolSystem.Application.DTOs;
using BasicSchoolSystem.Application.Tests.TestDoubles;
using BasicSchoolSystem.Application.UseCases.CreateCourse;
using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.Repositories;
using BasicSchoolSystem.Domain.ValueObjects;
using Moq;

namespace BasicSchoolSystem.Application.Tests.UseCases;

[TestFixture]
[Category("CreateCourseUseCase.ExecuteAsync")]
public class CreateCourseUseCaseTests
{
    private const int StoredCourseId = 7;

    private static readonly DateTimeOffset Now2026 = new(2026, 3, 15, 10, 30, 0, TimeSpan.Zero);

    private Mock<ICourseRepository> _courseRepository = null!;

    [SetUp]
    public void SetUp()
    {
        _courseRepository = new Mock<ICourseRepository>();
        _courseRepository
            .Setup(repository => repository.ExistsByNormalizedNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _courseRepository
            .Setup(repository => repository.GetHighestCodeSequenceAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((int?)null);
        _courseRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Course>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(StoredCourseId);
    }

    private CreateCourseUseCase CreateSut(DateTimeOffset? now = null) =>
        new(_courseRepository.Object, new FixedTimeProvider(now ?? Now2026));

    private static CreateCourseInput EnsinoMedioInput(string name = "Ensino Médio", int durationInPeriods = 3) =>
        new(name, EducationLevel.Medio, durationInPeriods, PeriodType.Year, Description: null);

    [Test]
    public async Task ExecuteAsync_NewCourse_ReturnsGeneratedCode()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var output = await sut.ExecuteAsync(EnsinoMedioInput());

        // Assert
        Assert.That(output.Code, Is.EqualTo("EM2026"));
    }

    [Test]
    public async Task ExecuteAsync_NewCourse_ReturnsStoredId()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var output = await sut.ExecuteAsync(EnsinoMedioInput());

        // Assert
        Assert.That(output.Id, Is.EqualTo(StoredCourseId));
    }

    [Test]
    public async Task ExecuteAsync_NameWithSurroundingSpaces_ReturnsTrimmedName()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var output = await sut.ExecuteAsync(EnsinoMedioInput(name: "  Ensino Médio  "));

        // Assert
        Assert.That(output.Name, Is.EqualTo("Ensino Médio"));
    }

    [Test]
    public async Task ExecuteAsync_NewCourse_StoresActiveCourseWithResolvedCode()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        await sut.ExecuteAsync(EnsinoMedioInput());

        // Assert
        _courseRepository.Verify(
            repository => repository.AddAsync(
                It.Is<Course>(course => course.Code.Value == "EM2026" && course.IsActive),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NewCourse_StoresCreationTimeFromProvider()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        await sut.ExecuteAsync(EnsinoMedioInput());

        // Assert
        _courseRepository.Verify(
            repository => repository.AddAsync(
                It.Is<Course>(course => course.CreatedAt == Now2026),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NewCourse_ChecksDuplicatesByNormalizedName()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        await sut.ExecuteAsync(EnsinoMedioInput(name: "Ensino  Médio"));

        // Assert
        _courseRepository.Verify(
            repository => repository.ExistsByNormalizedNameAsync("ENSINO MEDIO", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ExecuteAsync_DuplicateName_ThrowsDuplicateCourse()
    {
        // Arrange
        _courseRepository
            .Setup(repository => repository.ExistsByNormalizedNameAsync("ENSINO MEDIO", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var sut = CreateSut();

        // Act
        Task Act() => sut.ExecuteAsync(EnsinoMedioInput(name: "ENSINO MEDIO"));

        // Assert
        Assert.That(Act, Throws.TypeOf<DuplicateCourseException>());
    }

    [Test]
    public void ExecuteAsync_DuplicateName_NeverStoresCourse()
    {
        // Arrange
        _courseRepository
            .Setup(repository => repository.ExistsByNormalizedNameAsync("ENSINO MEDIO", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var sut = CreateSut();

        // Act
        Assert.That(() => sut.ExecuteAsync(EnsinoMedioInput(name: "ENSINO MEDIO")), Throws.Exception);

        // Assert
        _courseRepository.Verify(
            repository => repository.AddAsync(It.IsAny<Course>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestCase(null, "EM2026", Category = "CreateCourseUseCase.ExecuteAsync")]
    [TestCase(1, "EM2026-2", Category = "CreateCourseUseCase.ExecuteAsync")]
    [TestCase(2, "EM2026-3", Category = "CreateCourseUseCase.ExecuteAsync")]
    public async Task ExecuteAsync_HighestCodeSequence_ReturnsNextFreeCode(int? highestSequence, string expectedCode)
    {
        // Arrange
        _courseRepository
            .Setup(repository => repository.GetHighestCodeSequenceAsync("EM2026", It.IsAny<CancellationToken>()))
            .ReturnsAsync(highestSequence);
        var sut = CreateSut();

        // Act
        var output = await sut.ExecuteAsync(EnsinoMedioInput(name: "Engenharia Mecânica"));

        // Assert
        Assert.That(output.Code, Is.EqualTo(expectedCode));
    }

    [Test]
    public async Task ExecuteAsync_ProviderInNextYear_UsesProviderYear()
    {
        // Arrange
        var sut = CreateSut(now: new DateTimeOffset(2027, 1, 2, 9, 0, 0, TimeSpan.Zero));

        // Act
        var output = await sut.ExecuteAsync(EnsinoMedioInput());

        // Assert
        Assert.That(output.Code, Is.EqualTo("EM2027"));
    }

    [Test]
    public void ExecuteAsync_InvalidDuration_ThrowsInvalidCourseDuration()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        Task Act() => sut.ExecuteAsync(EnsinoMedioInput(durationInPeriods: 0));

        // Assert
        Assert.That(Act, Throws.TypeOf<InvalidCourseDurationException>());
    }

    [Test]
    public void ExecuteAsync_EmptyName_NeverQueriesRepository()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        Assert.That(() => sut.ExecuteAsync(EnsinoMedioInput(name: "  ")), Throws.TypeOf<InvalidCourseNameException>());

        // Assert
        _courseRepository.VerifyNoOtherCalls();
    }
}
