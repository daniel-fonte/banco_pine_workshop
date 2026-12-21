using BasicSchoolSystem.Application.DTOs;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.ConsoleApp.Views;

public sealed class CourseView(TextWriter output)
{
    private static readonly (EducationLevel Level, string Label)[] EducationLevelOptions =
    [
        (EducationLevel.Fundamental, "Fundamental"),
        (EducationLevel.Medio, "Médio"),
        (EducationLevel.Tecnico, "Técnico"),
        (EducationLevel.Superior, "Superior"),
    ];

    private static readonly (PeriodType Type, string Label)[] PeriodTypeOptions =
    [
        (PeriodType.Year, "Year"),
        (PeriodType.Semester, "Semester"),
    ];

    public void ShowRegistrationHeader() => output.WriteLine("\n--- Register course ---");

    public void ShowEducationLevelOptions()
    {
        output.WriteLine("Education levels:");
        foreach (var (level, label) in EducationLevelOptions)
        {
            output.WriteLine($"  {(int)level} - {label}");
        }
    }

    public void ShowPeriodTypeOptions()
    {
        output.WriteLine("Period types:");
        foreach (var (type, label) in PeriodTypeOptions)
        {
            output.WriteLine($"  {(int)type} - {label}");
        }
    }

    public void ShowCreated(CreateCourseOutput course) =>
        output.WriteLine($"Course '{course.Name}' registered with code {course.Code}.");

    public void ShowError(string message) => output.WriteLine($"Error: {message}");
}
