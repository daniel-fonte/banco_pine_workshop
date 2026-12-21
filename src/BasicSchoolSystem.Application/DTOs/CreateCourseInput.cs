using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Application.DTOs;

public sealed record CreateCourseInput(
    string Name,
    EducationLevel EducationLevel,
    int DurationInPeriods,
    PeriodType PeriodType,
    string? Description);
