using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.Tests.Exceptions;

[TestFixture]
[Category("InvalidEducationLevelException")]
public class InvalidEducationLevelExceptionTests
{
    [Test]
    public void Constructor_ReturnsMessageSayingEducationLevelIsInvalid()
    {
        // Arrange & Act
        var exception = new InvalidEducationLevelException(9);

        // Assert
        Assert.That(exception.Message, Is.EqualTo("The education level is invalid (received 9)."));
    }

    [Test]
    public void Constructor_KeepsReceivedEducationLevelId()
    {
        // Arrange & Act
        var exception = new InvalidEducationLevelException(9);

        // Assert
        Assert.That(exception.EducationLevelId, Is.EqualTo(9));
    }

    [Test]
    public void Constructor_IsADomainException()
    {
        // Arrange & Act
        var exception = new InvalidEducationLevelException(9);

        // Assert
        Assert.That(exception, Is.InstanceOf<DomainException>());
    }
}
