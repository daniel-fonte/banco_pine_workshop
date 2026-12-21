using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Infrastructure.Tests.TestSupport;

internal static class CourseBuilder
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 3, 15, 10, 30, 0, TimeSpan.Zero);

    /// <summary>A valid course; the code is generated from the name for 2026 unless <paramref name="sequence"/> is given.</summary>
    public static Course Build(string name, int? sequence = null, string? description = null)
    {
        var courseName = CourseName.Create(name);
        var code = CourseCode.Generate(courseName, 2026);
        if (sequence is not null)
        {
            code = code.WithSequence(sequence.Value);
        }

        return Course.Create(courseName, EducationLevel.Medio, 3, PeriodType.Year, description, code, CreatedAt);
    }
}
