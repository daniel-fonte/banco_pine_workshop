using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Tests.ValueObjects;

[TestFixture]
[Category("CourseCode.Generate")]
public class CourseCodeGenerateTests
{
    private const int Year = 2026;

    [TestCase("Análise e Desenvolvimento de Sistemas", "ADS2026", Category = "CourseCode.Generate")]
    [TestCase("Ensino Médio", "EM2026", Category = "CourseCode.Generate")]
    [TestCase("Ensino Fundamental", "EF2026", Category = "CourseCode.Generate")]
    public void Generate_MultiWordName_UsesInitialOfEachRelevantWord(string name, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase("Técnico em Informática", "TI2026", Category = "CourseCode.Generate")]
    [TestCase("Ótica Única", "OU2026", Category = "CourseCode.Generate")]
    public void Generate_NameWithAccents_RemovesAccents(string name, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase("Administração", "ADM2026", Category = "CourseCode.Generate")]
    [TestCase("ensino", "ENS2026", Category = "CourseCode.Generate")]
    [TestCase("Música", "MUS2026", Category = "CourseCode.Generate")]
    public void Generate_SingleWordName_UsesFirstThreeLetters(string name, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase("TI", "TI2026", Category = "CourseCode.Generate")]
    [TestCase("x", "X2026", Category = "CourseCode.Generate")]
    public void Generate_SingleWordShorterThanThreeLetters_UsesAllLetters(string name, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase("Gestão DE Recursos Humanos", "GRH2026", Category = "CourseCode.Generate")]
    [TestCase("Gestão de Recursos Humanos", "GRH2026", Category = "CourseCode.Generate")]
    [TestCase("Gestão De Recursos Humanos", "GRH2026", Category = "CourseCode.Generate")]
    [TestCase("Artes E Música", "AM2026", Category = "CourseCode.Generate")]
    [TestCase("Ciência DA Computação", "CC2026", Category = "CourseCode.Generate")]
    [TestCase("Educação PARA Jovens COM Adultos", "EJA2026", Category = "CourseCode.Generate")]
    [TestCase("O Curso das Artes nos Campos", "CAC2026", Category = "CourseCode.Generate")]
    public void Generate_NameWithConnectivesInAnyCase_IgnoresConnectives(string name, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase("Administração 2", "ADM2026", Category = "CourseCode.Generate")]
    public void Generate_WordsWithoutLetters_AreIgnored(string name, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create(name);

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase("de e 123", Category = "CourseCode.Generate")]
    [TestCase("da do", Category = "CourseCode.Generate")]
    [TestCase("2026", Category = "CourseCode.Generate")]
    public void Generate_NameWithoutRelevantWords_ThrowsWithoutWordMessage(string name)
    {
        // Arrange
        var courseName = CourseName.Create(name);
        void Act() => CourseCode.Generate(courseName, Year);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<InvalidCourseNameException>()
            .With.Message.EqualTo("The course name must contain at least one word."));
    }

    [TestCase(2026, "EM2026", Category = "CourseCode.Generate")]
    [TestCase(2027, "EM2027", Category = "CourseCode.Generate")]
    public void Generate_AppendsYear(int year, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create("Ensino Médio");

        // Act
        var code = CourseCode.Generate(courseName, year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [TestCase(999, Category = "CourseCode.Generate")]
    [TestCase(10000, Category = "CourseCode.Generate")]
    public void Generate_YearWithoutFourDigits_ThrowsArgumentOutOfRange(int year)
    {
        // Arrange
        var courseName = CourseName.Create("Ensino Médio");
        void Act() => CourseCode.Generate(courseName, year);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase(1000, "EM1000", Category = "CourseCode.Generate")]
    [TestCase(9999, "EM9999", Category = "CourseCode.Generate")]
    public void Generate_FourDigitYearBoundaries_AppendsYear(int year, string expectedCode)
    {
        // Arrange
        var courseName = CourseName.Create("Ensino Médio");

        // Act
        var code = CourseCode.Generate(courseName, year);

        // Assert
        Assert.That(code.Value, Is.EqualTo(expectedCode));
    }

    [Test]
    [Category("CourseCode.Generate")]
    public void Generate_BaseCodeEqualsValue()
    {
        // Arrange
        var courseName = CourseName.Create("Ensino Médio");

        // Act
        var code = CourseCode.Generate(courseName, Year);

        // Assert
        Assert.That(code.BaseCode, Is.EqualTo(code.Value));
    }

    [Test]
    [Category("CourseCode.Generate")]
    public void Generate_NullName_ThrowsArgumentNull()
    {
        // Arrange
        static void Act() => CourseCode.Generate(null!, Year);

        // Act & Assert
        Assert.That(Act, Throws.TypeOf<ArgumentNullException>());
    }
}
