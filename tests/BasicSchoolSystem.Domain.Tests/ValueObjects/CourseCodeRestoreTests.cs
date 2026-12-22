using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.ValueObjects;

[TestFixture]
[Category("CourseCode.Restore")]
public class CourseCodeRestoreTests
{
    [TestCase("EM2026", Category = "CourseCode.Restore")]
    [TestCase("EM2026-2", Category = "CourseCode.Restore")]
    [TestCase("EM2026-10", Category = "CourseCode.Restore")]
    public void Restore_StoredCode_KeepsValue(string storedCode)
    {
        // Arrange & Act
        var code = CourseCode.Restore(storedCode);

        // Assert
        Assert.That(code.Value, Is.EqualTo(storedCode));
    }

    [TestCase("EM2026", "EM2026", Category = "CourseCode.Restore")]
    [TestCase("EM2026-2", "EM2026", Category = "CourseCode.Restore")]
    [TestCase("EM2026-10", "EM2026", Category = "CourseCode.Restore")]
    public void Restore_StoredCode_ExtractsBaseCode(string storedCode, string expectedBaseCode)
    {
        // Arrange & Act
        var code = CourseCode.Restore(storedCode);

        // Assert
        Assert.That(code.BaseCode, Is.EqualTo(expectedBaseCode));
    }

    [TestCase(null, Category = "CourseCode.Restore")]
    [TestCase("", Category = "CourseCode.Restore")]
    [TestCase("   ", Category = "CourseCode.Restore")]
    public void Restore_MissingValue_Throws(string? storedCode)
    {
        // Arrange
        void Act() => CourseCode.Restore(storedCode!);

        // Act & Assert
        Assert.That(Act, Throws.InstanceOf<ArgumentException>());
    }
}
