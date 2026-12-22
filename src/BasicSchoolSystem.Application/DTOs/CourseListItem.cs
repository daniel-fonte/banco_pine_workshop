using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Application.DTOs;

public sealed record CourseListItem(
    string Code,
    string Name,
    EducationLevel EducationLevel,
    int DurationInPeriods,
    PeriodType PeriodType,
    bool IsActive);
