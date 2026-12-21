using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.Tests.Exceptions;

[TestFixture]
[Category("DuplicateCourseException")]
public class DuplicateCourseExceptionTests
{
    [Test]
    public void Constructor_ReturnsMessageSayingCourseAlreadyExists()
    {
        // Arrange & Act
        var exception = new DuplicateCourseException("Ensino Médio");

        // Assert
        Assert.That(exception.Message, Is.EqualTo("The course 'Ensino Médio' already exists."));
    }

    [Test]
    public void Constructor_KeepsCourseName()
    {
        // Arrange & Act
        var exception = new DuplicateCourseException("Ensino Médio");

        // Assert
        Assert.That(exception.CourseName, Is.EqualTo("Ensino Médio"));
    }

    [Test]
    public void Constructor_IsADomainException()
    {
        // Arrange & Act
        var exception = new DuplicateCourseException("Ensino Médio");

        // Assert
        Assert.That(exception, Is.InstanceOf<DomainException>());
    }
}
