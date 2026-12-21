using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.Entities;

[TestFixture]
[Category("Course.Create")]
public class CourseCreateTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 3, 15, 10, 30, 0, TimeSpan.Zero);

    private static readonly CourseName Name = CourseName.Create("Ensino Médio");

    private static readonly CourseCode Code = CourseCode.Generate(Name, 2026);

    private static Course CreateCourse(
        EducationLevel educationLevel = EducationLevel.Medio,
        int durationInPeriods = 3,
        PeriodType periodType = PeriodType.Year,
        string? description = "Three-year secondary education") =>
        Course.Create(Name, educationLevel, durationInPeriods, periodType, description, Code, CreatedAt);

    [Test]
    public void Create_ValidData_KeepsName()
    {
        // Arrange & Act
        var course = CreateCourse();

        // Assert
        Assert.That(course.Name, Is.SameAs(Name));
    }

    [Test]
    public void Create_ValidData_KeepsCode()
    {
        // Arrange & Act
        var course = CreateCourse();

        // Assert
        Assert.That(course.Code, Is.SameAs(Code));
    }

    [TestCase(EducationLevel.Fundamental, Category = "Course.Create")]
    [TestCase(EducationLevel.Medio, Category = "Course.Create")]
    [TestCase(EducationLevel.Tecnico, Category = "Course.Create")]
    [TestCase(EducationLevel.Superior, Category = "Course.Create")]
    public void Create_DefinedEducationLevel_KeepsEducationLevel(EducationLevel educationLevel)
    {
        // Arrange & Act
        var course = CreateCourse(educationLevel: educationLevel);

        // Assert
        Assert.That(course.EducationLevel, Is.EqualTo(educationLevel));
    }

    [TestCase(0, Category = "Course.Create")]
    [TestCase(5, Category = "Course.Create")]
    [TestCase(-1, Category = "Course.Create")]
    public void Create_UndefinedEducationLevel_ThrowsInvalidEducationLevel(int educationLevelId)
    {
        // Arrange
        void Act() => CreateCourse(educationLevel: (EducationLevel)educationLevelId);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<InvalidEducationLevelException>());
    }

    [TestCase(1, Category = "Course.Create")]
    [TestCase(3, Category = "Course.Create")]
    [TestCase(10, Category = "Course.Create")]
    public void Create_DurationGreaterThanZero_KeepsDuration(int durationInPeriods)
    {
        // Arrange & Act
        var course = CreateCourse(durationInPeriods: durationInPeriods);

        // Assert
        Assert.That(course.DurationInPeriods, Is.EqualTo(durationInPeriods));
    }

    [TestCase(0, Category = "Course.Create")]
    [TestCase(-1, Category = "Course.Create")]
    [TestCase(int.MinValue, Category = "Course.Create")]
    public void Create_DurationZeroOrLess_ThrowsInvalidDuration(int durationInPeriods)
    {
        // Arrange
        void Act() => CreateCourse(durationInPeriods: durationInPeriods);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<InvalidCourseDurationException>());
    }

    [TestCase(PeriodType.Year, Category = "Course.Create")]
    [TestCase(PeriodType.Semester, Category = "Course.Create")]
    public void Create_DefinedPeriodType_KeepsPeriodType(PeriodType periodType)
    {
        // Arrange & Act
        var course = CreateCourse(periodType: periodType);

        // Assert
        Assert.That(course.PeriodType, Is.EqualTo(periodType));
    }

    [TestCase(0, Category = "Course.Create")]
    [TestCase(3, Category = "Course.Create")]
    public void Create_UndefinedPeriodType_ThrowsArgumentOutOfRange(int periodTypeId)
    {
        // Arrange
        void Act() => CreateCourse(periodType: (PeriodType)periodTypeId);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void Create_WithDescription_KeepsDescription()
    {
        // Arrange & Act
        var course = CreateCourse(description: "Three-year secondary education");

        // Assert
        Assert.That(course.Description, Is.EqualTo("Three-year secondary education"));
    }

    [Test]
    public void Create_DescriptionWithSurroundingWhitespace_TrimsDescription()
    {
        // Arrange & Act
        var course = CreateCourse(description: "  Evening classes  ");

        // Assert
        Assert.That(course.Description, Is.EqualTo("Evening classes"));
    }

    [TestCase(null, Category = "Course.Create")]
    [TestCase("", Category = "Course.Create")]
    [TestCase("   ", Category = "Course.Create")]
    public void Create_WithoutDescription_StoresNoDescription(string? description)
    {
        // Arrange & Act
        var course = CreateCourse(description: description);

        // Assert
        Assert.That(course.Description, Is.Null);
    }

    [Test]
    public void Create_ValidData_IsActive()
    {
        // Arrange & Act
        var course = CreateCourse();

        // Assert
        Assert.That(course.IsActive, Is.True);
    }

    [Test]
    public void Create_ValidData_KeepsCreatedAt()
    {
        // Arrange & Act
        var course = CreateCourse();

        // Assert
        Assert.That(course.CreatedAt, Is.EqualTo(CreatedAt));
    }

    [Test]
    public void Create_ValidData_HasNoIdYet()
    {
        // Arrange & Act
        var course = CreateCourse();

        // Assert
        Assert.That(course.Id, Is.Zero);
    }

    [Test]
    public void Create_NullName_ThrowsArgumentNull()
    {
        // Arrange
        static void Act() => Course.Create(
            null!, EducationLevel.Medio, 3, PeriodType.Year, null, Code, CreatedAt);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void Create_NullCode_ThrowsArgumentNull()
    {
        // Arrange
        static void Act() => Course.Create(
            Name, EducationLevel.Medio, 3, PeriodType.Year, null, null!, CreatedAt);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentNullException>());
    }
}
