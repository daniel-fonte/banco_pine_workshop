using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.Tests.Exceptions;

[TestFixture]
[Category("InvalidCourseNameException")]
public class InvalidCourseNameExceptionTests
{
    [Test]
    [Category("InvalidCourseNameException.Required")]
    public void Required_ReturnsMessageSayingNameIsRequired()
    {
        // Arrange & Act
        var exception = InvalidCourseNameException.Required();

        // Assert
        Assert.That(exception.Message, Is.EqualTo("The course name is required."));
    }

    [Test]
    [Category("InvalidCourseNameException.TooLong")]
    public void TooLong_ReturnsMessageWithMaximumLength()
    {
        // Arrange
        const int maxLength = 100;

        // Act
        var exception = InvalidCourseNameException.TooLong(maxLength);

        // Assert
        Assert.That(exception.Message, Is.EqualTo("The course name must be at most 100 characters long."));
    }

    [Test]
    [Category("InvalidCourseNameException.WithoutRelevantWord")]
    public void WithoutRelevantWord_ReturnsMessageSayingNameNeedsAWord()
    {
        // Arrange & Act
        var exception = InvalidCourseNameException.WithoutRelevantWord();

        // Assert
        Assert.That(exception.Message, Is.EqualTo("The course name must contain at least one word."));
    }

    [Test]
    [Category("InvalidCourseNameException.Required")]
    public void Required_IsADomainException()
    {
        // Arrange & Act
        var exception = InvalidCourseNameException.Required();

        // Assert
        Assert.That(exception, Is.InstanceOf<DomainException>());
    }
}
