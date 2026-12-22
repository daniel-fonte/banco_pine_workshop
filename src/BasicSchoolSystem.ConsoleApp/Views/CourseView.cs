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

    private static readonly string[] ListHeader = ["Code", "Name", "Level", "Duration", "Status"];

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

    public void ShowList(IReadOnlyList<CourseListItem> courses)
    {
        output.WriteLine("\n--- Courses ---");

        if (courses.Count == 0)
        {
            output.WriteLine("No courses registered.");
            return;
        }

        string[][] lines = [ListHeader, .. courses.Select(ToListRow)];
        var columnWidths = ListHeader
            .Select((_, column) => lines.Max(line => line[column].Length))
            .ToArray();

        foreach (var line in lines)
        {
            var cells = line.Select((cell, column) => cell.PadRight(columnWidths[column]));
            output.WriteLine(string.Join("  ", cells).TrimEnd());
        }
    }

    public void ShowError(string message) => output.WriteLine($"Error: {message}");

    private static string[] ToListRow(CourseListItem course) =>
    [
        course.Code,
        course.Name,
        EducationLevelOptions.First(option => option.Level == course.EducationLevel).Label,
        $"{course.DurationInPeriods} ({PeriodTypeOptions.First(option => option.Type == course.PeriodType).Label})",
        course.IsActive ? "Active" : "Inactive",
    ];
}
