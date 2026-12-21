using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.ValueObjects;

[TestFixture]
[Category("CourseName.Normalized")]
public class CourseNameNormalizedTests
{
    [TestCase("Ensino Médio", "ENSINO MEDIO", Category = "CourseName.Normalized")]
    [TestCase("ensino medio", "ENSINO MEDIO", Category = "CourseName.Normalized")]
    [TestCase("Administração", "ADMINISTRACAO", Category = "CourseName.Normalized")]
    [TestCase("Técnico em Informática", "TECNICO EM INFORMATICA", Category = "CourseName.Normalized")]
    [TestCase("Ensino  Médio", "ENSINO MEDIO", Category = "CourseName.Normalized")]
    [TestCase("Ensino \t Médio", "ENSINO MEDIO", Category = "CourseName.Normalized")]
    [TestCase("Gestão Ãéíõüç", "GESTAO AEIOUC", Category = "CourseName.Normalized")]
    public void Normalized_RemovesAccentsUppercasesAndCollapsesWhitespace(string name, string expectedNormalized)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var normalized = courseName.Normalized;

        // Assert
        Assert.That(normalized, Is.EqualTo(expectedNormalized));
    }

    [Test]
    [Category("CourseName.Normalized")]
    public void Normalized_NamesDifferingOnlyInCaseAccentsAndSpacing_AreEqual()
    {
        // Arrange
        var plainName = CourseName.Create("ENSINO MEDIO");
        var accentedName = CourseName.Create("Ensino  Médio");

        // Act
        var areEqual = plainName.Normalized == accentedName.Normalized;

        // Assert
        Assert.That(areEqual, Is.True);
    }

    [Test]
    [Category("CourseName.Normalized")]
    public void Normalized_KeepsValueAsTyped()
    {
        // Arrange
        var courseName = CourseName.Create("Ensino  Médio");

        // Act
        var value = courseName.Value;

        // Assert
        Assert.That(value, Is.EqualTo("Ensino  Médio"));
    }
}
