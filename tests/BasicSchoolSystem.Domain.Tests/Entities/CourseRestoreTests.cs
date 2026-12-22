using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.Entities;

[TestFixture]
[Category("Course.Restore")]
public class CourseRestoreTests
{
    private const int StoredId = 7;

    private static readonly DateTimeOffset CreatedAt = new(2026, 3, 15, 10, 30, 0, TimeSpan.FromHours(-3));

    private static readonly CourseName Name = CourseName.Create("Ensino Médio");

    private static readonly CourseCode Code = CourseCode.Restore("EM2026-2");

    private static Course RestoreCourse(
        string? description = "Three-year secondary education",
        bool isActive = true) =>
        Course.Restore(
            StoredId, Code, Name, EducationLevel.Medio, 3, PeriodType.Year, description, isActive, CreatedAt);

    [Test]
    public void Restore_StoredCourse_KeepsAllValues()
    {
        // Arrange & Act
        var course = RestoreCourse(description: "Three-year secondary education");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(course.Id, Is.EqualTo(StoredId), nameof(Course.Id));
            Assert.That(course.Code, Is.SameAs(Code), nameof(Course.Code));
            Assert.That(course.Name, Is.SameAs(Name), nameof(Course.Name));
            Assert.That(course.EducationLevel, Is.EqualTo(EducationLevel.Medio), nameof(Course.EducationLevel));
            Assert.That(course.DurationInPeriods, Is.EqualTo(3), nameof(Course.DurationInPeriods));
            Assert.That(course.PeriodType, Is.EqualTo(PeriodType.Year), nameof(Course.PeriodType));
            Assert.That(
                course.Description, Is.EqualTo("Three-year secondary education"), nameof(Course.Description));
            Assert.That(course.IsActive, Is.True, nameof(Course.IsActive));

            // EqualsExact also compares the offset, which DateTimeOffset equality ignores.
            Assert.That(course.CreatedAt.EqualsExact(CreatedAt), Is.True, nameof(Course.CreatedAt));
        });
    }

    [TestCase(true, Category = "Course.Restore")]
    [TestCase(false, Category = "Course.Restore")]
    public void Restore_StoredStatus_IsKept(bool isActive)
    {
        // Arrange & Act
        var course = RestoreCourse(isActive: isActive);

        // Assert
        Assert.That(course.IsActive, Is.EqualTo(isActive));
    }

    [Test]
    public void Restore_NoDescription_KeepsNull()
    {
        // Arrange & Act
        var course = RestoreCourse(description: null);

        // Assert
        Assert.That(course.Description, Is.Null);
    }

    [Test]
    public void Restore_NullCode_Throws()
    {
        // Arrange
        static void Act() => Course.Restore(
            StoredId, null!, Name, EducationLevel.Medio, 3, PeriodType.Year, null, true, CreatedAt);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void Restore_NullName_Throws()
    {
        // Arrange
        static void Act() => Course.Restore(
            StoredId, Code, null!, EducationLevel.Medio, 3, PeriodType.Year, null, true, CreatedAt);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentNullException>());
    }
}
