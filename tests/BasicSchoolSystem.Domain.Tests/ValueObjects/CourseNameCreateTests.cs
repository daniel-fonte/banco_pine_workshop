using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.ValueObjects;

[TestFixture]
[Category("CourseName.Create")]
public class CourseNameCreateTests
{
    [TestCase(null, Category = "CourseName.Create")]
    [TestCase("", Category = "CourseName.Create")]
    [TestCase("   ", Category = "CourseName.Create")]
    [TestCase("\t\n", Category = "CourseName.Create")]
    public void Create_EmptyOrWhitespaceName_ThrowsRequiredMessage(string? name)
    {
        // Arrange
        void Act() => CourseName.Create(name);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<InvalidCourseNameException>()
            .With.Message.EqualTo("The course name is required."));
    }

    [TestCase(1, Category = "CourseName.Create")]
    [TestCase(99, Category = "CourseName.Create")]
    [TestCase(100, Category = "CourseName.Create")]
    public void Create_NameUpToMaxLength_KeepsName(int length)
    {
        // Arrange
        var name = new string('A', length);

        // Act
        var courseName = CourseName.Create(name);

        // Assert
        Assert.That(courseName.Value, Is.EqualTo(name));
    }

    [TestCase(101, Category = "CourseName.Create")]
    [TestCase(150, Category = "CourseName.Create")]
    public void Create_NameAboveMaxLength_ThrowsMaxLengthMessage(int length)
    {
        // Arrange
        var name = new string('A', length);
        void Act() => CourseName.Create(name);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<InvalidCourseNameException>()
            .With.Message.EqualTo("The course name must be at most 100 characters long."));
    }

    [Test]
    [Category("CourseName.Create")]
    public void Create_MaxLengthAfterTrimming_KeepsTrimmedName()
    {
        // Arrange
        var hundredCharacters = new string('A', 100);
        var name = $"  {hundredCharacters}  ";

        // Act
        var courseName = CourseName.Create(name);

        // Assert
        Assert.That(courseName.Value, Is.EqualTo(hundredCharacters));
    }

    [TestCase("  Ensino Médio  ", "Ensino Médio", Category = "CourseName.Create")]
    [TestCase("\tEnsino Médio\n", "Ensino Médio", Category = "CourseName.Create")]
    [TestCase("Ensino Médio", "Ensino Médio", Category = "CourseName.Create")]
    public void Create_NameWithSurroundingWhitespace_TrimsName(string name, string expectedValue)
    {
        // Arrange & Act
        var courseName = CourseName.Create(name);

        // Assert
        Assert.That(courseName.Value, Is.EqualTo(expectedValue));
    }
}
