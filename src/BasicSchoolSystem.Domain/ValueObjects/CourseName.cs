using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.ValueObjects;

public sealed class CourseName
{
    public const int MaxLength = 100;

    private CourseName(string value)
    {
        Value = value;
    }

    /// <summary>The trimmed name, as typed by the user.</summary>
    public string Value { get; }

    public static CourseName Create(string? name)
    {
        var trimmedName = name?.Trim() ?? string.Empty;

        if (trimmedName.Length == 0)
        {
            throw InvalidCourseNameException.Required();
        }

        if (trimmedName.Length > MaxLength)
        {
            throw InvalidCourseNameException.TooLong(MaxLength);
        }

        return new CourseName(trimmedName);
    }

    public override string ToString() => Value;
}
