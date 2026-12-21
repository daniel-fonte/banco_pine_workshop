using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.ValueObjects;

[TestFixture]
[Category("CourseCode.WithSequence")]
public class CourseCodeWithSequenceTests
{
    private static CourseCode CreateBaseCode() =>
        CourseCode.Generate(CourseName.Create("Ensino Médio"), 2026);

    [TestCase(2, "EM2026-2", Category = "CourseCode.WithSequence")]
    [TestCase(3, "EM2026-3", Category = "CourseCode.WithSequence")]
    [TestCase(10, "EM2026-10", Category = "CourseCode.WithSequence")]
    public void WithSequence_ValidSequence_AppendsSuffix(int sequence, string expectedCode)
    {
        // Arrange
        var baseCode = CreateBaseCode();

        // Act
        var code = baseCode.WithSequence(sequence);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase(1, Category = "CourseCode.WithSequence")]
    [TestCase(0, Category = "CourseCode.WithSequence")]
    [TestCase(-1, Category = "CourseCode.WithSequence")]
    public void WithSequence_SequenceBelowTwo_ThrowsArgumentOutOfRange(int sequence)
    {
        // Arrange
        var baseCode = CreateBaseCode();
        void Act() => baseCode.WithSequence(sequence);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    [Category("CourseCode.WithSequence")]
    public void WithSequence_KeepsBaseCode()
    {
        // Arrange
        var baseCode = CreateBaseCode();

        // Act
        var code = baseCode.WithSequence(2);

        // Assert
        Assert.That(code.BaseCode, Is.EqualTo("EM2026"));
    }

    [Test]
    [Category("CourseCode.WithSequence")]
    public void WithSequence_OnSuffixedCode_ReplacesSuffix()
    {
        // Arrange
        var suffixedCode = CreateBaseCode().WithSequence(2);

        // Act
        var code = suffixedCode.WithSequence(3);

        // Assert
        Assert.That(code.Value, Is.EqualTo("EM2026-3"));
    }

    [Test]
    [Category("CourseCode.WithSequence")]
    public void WithSequence_DoesNotChangeOriginalCode()
    {
        // Arrange
        var baseCode = CreateBaseCode();

        // Act
        _ = baseCode.WithSequence(2);

        // Assert
        Assert.That(baseCode.Value, Is.EqualTo("EM2026"));
    }
}
