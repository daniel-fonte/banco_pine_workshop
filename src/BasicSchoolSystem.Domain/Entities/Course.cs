using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Domain.Entities;

/// <summary>A long-running program offered by the school, such as "Ensino Médio".</summary>
public sealed class Course
{
    private Course(
        int id,
        CourseCode code,
        CourseName name,
        EducationLevel educationLevel,
        int durationInPeriods,
        PeriodType periodType,
        string? description,
        bool isActive,
        DateTimeOffset createdAt)
    {
        Id = id;
        Code = code;
        Name = name;
        EducationLevel = educationLevel;
        DurationInPeriods = durationInPeriods;
        PeriodType = periodType;
        Description = description;
        IsActive = isActive;
        CreatedAt = createdAt;
    }

    /// <summary>Database identifier; 0 until the course is stored.</summary>
    public int Id { get; private set; }

    public CourseCode Code { get; }

    public CourseName Name { get; }

    public EducationLevel EducationLevel { get; }

    public int DurationInPeriods { get; }

    public PeriodType PeriodType { get; }

    public string? Description { get; }

    public bool IsActive { get; }

    public DateTimeOffset CreatedAt { get; }

    public static Course Create(
        CourseName name,
        EducationLevel educationLevel,
        int durationInPeriods,
        PeriodType periodType,
        string? description,
        CourseCode code,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(code);

        if (durationInPeriods <= 0)
        {
            throw new InvalidCourseDurationException(durationInPeriods);
        }

        if (!Enum.IsDefined(educationLevel))
        {
            throw new InvalidEducationLevelException((int)educationLevel);
        }

        if (!Enum.IsDefined(periodType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(periodType), periodType, "The period type is not defined.");
        }

        var trimmedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();

        return new Course(
            id: 0,
            code,
            name,
            educationLevel,
            durationInPeriods,
            periodType,
            trimmedDescription,
            isActive: true,
            createdAt);
    }

    /// <summary>
    /// Rebuilds a course that is already stored, keeping every value unchanged.
    /// Only for stored data: the course rules are not checked again; new courses go through <see cref="Create"/>.
    /// </summary>
    public static Course Restore(
        int id,
        CourseCode code,
        CourseName name,
        EducationLevel educationLevel,
        int durationInPeriods,
        PeriodType periodType,
        string? description,
        bool isActive,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(name);

        return new Course(
            id, code, name, educationLevel, durationInPeriods, periodType, description, isActive, createdAt);
    }
}
