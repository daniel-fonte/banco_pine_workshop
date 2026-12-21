using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.Tests.Exceptions;

[TestFixture]
[Category("InvalidCourseDurationException")]
public class InvalidCourseDurationExceptionTests
{
    [Test]
    public void Constructor_ReturnsMessageSayingDurationMustBeGreaterThanZero()
    {
        // Arrange & Act
        var exception = new InvalidCourseDurationException(0);

        // Assert
        Assert.That(exception.Message, Is.EqualTo("The course duration must be greater than zero (received 0)."));
    }

    [Test]
    public void Constructor_KeepsReceivedDuration()
    {
        // Arrange & Act
        var exception = new InvalidCourseDurationException(-3);

        // Assert
        Assert.That(exception.DurationInPeriods, Is.EqualTo(-3));
    }

    [Test]
    public void Constructor_IsADomainException()
    {
        // Arrange & Act
        var exception = new InvalidCourseDurationException(0);

        // Assert
        Assert.That(exception, Is.InstanceOf<DomainException>());
    }
}
