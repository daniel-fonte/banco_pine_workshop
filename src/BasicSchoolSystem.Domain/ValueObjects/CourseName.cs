using System.Globalization;
using System.Text;
using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.ValueObjects;

public sealed class CourseName
{
    public const int MaxLength = 100;

    private CourseName(string value)
    {
        Value = value;
        Normalized = Normalize(value);
    }

    /// <summary>The trimmed name, as typed by the user.</summary>
    public string Value { get; }

    /// <summary>
    /// The name in uppercase, without accents and with inner whitespace collapsed to single spaces.
    /// Two names with the same normalized form are the same course.
    /// </summary>
    public string Normalized { get; }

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

    private static string Normalize(string value)
    {
        var decomposedValue = value.Normalize(NormalizationForm.FormD);
        var withoutAccents = new StringBuilder(decomposedValue.Length);

        foreach (var character in decomposedValue)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                withoutAccents.Append(character);
            }
        }

        var words = withoutAccents
            .ToString()
            .Normalize(NormalizationForm.FormC)
            .ToUpperInvariant()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        return string.Join(' ', words);
    }
}
