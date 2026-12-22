using BasicSchoolSystem.Application.DTOs;
using BasicSchoolSystem.Application.UseCases.ListCourses;
using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Repositories;
using BasicSchoolSystem.Domain.ValueObjects;
using Moq;

namespace BasicSchoolSystem.Application.Tests.UseCases;

[TestFixture]
[Category("ListCoursesUseCase.ExecuteAsync")]
public class ListCoursesUseCaseTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 3, 15, 10, 30, 0, TimeSpan.Zero);

    private Mock<ICourseRepository> _courseRepository = null!;

    [SetUp]
    public void SetUp() => _courseRepository = new Mock<ICourseRepository>();

    private ListCoursesUseCase CreateSut(params Course[] storedCourses)
    {
        _courseRepository
            .Setup(repository => repository.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(storedCourses);
        return new ListCoursesUseCase(_courseRepository.Object);
    }

    private static Course StoredCourse(string name = "Ensino Médio", string code = "EM2026", bool isActive = true) =>
        Course.Restore(
            id: 7,
            CourseCode.Restore(code),
            CourseName.Create(name),
            EducationLevel.Medio,
            durationInPeriods: 3,
            PeriodType.Year,
            description: null,
            isActive,
            CreatedAt);

    [Test]
    public async Task ExecuteAsync_StoredCourse_MapsToListItem()
    {
        // Arrange
        var sut = CreateSut(StoredCourse(name: "Ensino Médio", code: "EM2026-2"));

        // Act
        var items = await sut.ExecuteAsync();

        // Assert
        var expectedItem = new CourseListItem(
            "EM2026-2", "Ensino Médio", EducationLevel.Medio, 3, PeriodType.Year, IsActive: true);
        Assert.That(items, Is.EqualTo(new[] { expectedItem }));
    }

    [Test]
    public async Task ExecuteAsync_InactiveCourse_IsListedAsInactive()
    {
        // Arrange
        var sut = CreateSut(StoredCourse(isActive: false));

        // Act
        var items = await sut.ExecuteAsync();

        // Assert
        Assert.That(items.Select(item => item.IsActive), Is.EqualTo(new[] { false }));
    }

    [Test]
    public async Task ExecuteAsync_CoursesExist_KeepsRepositoryOrder()
    {
        // Arrange
        var sut = CreateSut(
            StoredCourse(name: "Zootecnia", code: "ZOO2026"),
            StoredCourse(name: "Biologia", code: "BIO2026"));

        // Act
        var items = await sut.ExecuteAsync();

        // Assert
        Assert.That(items.Select(item => item.Name), Is.EqualTo(new[] { "Zootecnia", "Biologia" }));
    }

    [Test]
    public async Task ExecuteAsync_NoCourses_ReturnsEmptyList()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var items = await sut.ExecuteAsync();

        // Assert
        Assert.That(items, Is.Empty);
    }

    [Test]
    public async Task ExecuteAsync_CancellationToken_IsPassedToRepository()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var sut = CreateSut();

        // Act
        await sut.ExecuteAsync(cancellationTokenSource.Token);

        // Assert
        _courseRepository.Verify(repository => repository.ListAsync(cancellationTokenSource.Token), Times.Once);
    }
}
