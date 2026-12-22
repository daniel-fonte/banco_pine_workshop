using BasicSchoolSystem.Application.UseCases.CreateCourse;
using BasicSchoolSystem.Application.UseCases.ListCourses;
using BasicSchoolSystem.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace BasicSchoolSystem.Application.Tests;

[TestFixture]
[Category("DependencyInjection.AddApplication")]
public class DependencyInjectionTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Mock.Of<ICourseRepository>());
        services.AddApplication();
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    [Test]
    public void AddApplication_ResolvesCreateCourseUseCase()
    {
        // Arrange
        using var provider = BuildProvider();

        // Act
        var useCase = provider.GetService<ICreateCourseUseCase>();

        // Assert
        Assert.That(useCase, Is.InstanceOf<CreateCourseUseCase>());
    }

    [Test]
    public void AddApplication_ResolvesListCoursesUseCase()
    {
        // Arrange
        using var provider = BuildProvider();

        // Act
        var useCase = provider.GetService<IListCoursesUseCase>();

        // Assert
        Assert.That(useCase, Is.InstanceOf<ListCoursesUseCase>());
    }

    [Test]
    public void AddApplication_RegistersSystemTimeProvider()
    {
        // Arrange
        using var provider = BuildProvider();

        // Act
        var timeProvider = provider.GetService<TimeProvider>();

        // Assert
        Assert.That(timeProvider, Is.SameAs(TimeProvider.System));
    }
}
