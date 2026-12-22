using System.Globalization;
using BasicSchoolSystem.Domain.Exceptions;

namespace BasicSchoolSystem.Domain.ValueObjects;

/// <summary>
/// Short course code built from the relevant words of the course name and the creation year,
/// such as <c>ADS2026</c>, optionally followed by a sequence suffix (<c>EM2026-2</c>).
/// </summary>
public sealed class CourseCode
{
    private const int SingleWordPrefixLength = 3;
    private const int FirstSuffixedSequence = 2;
    private const char SequenceSeparator = '-';

    // Compared against CourseName.Normalized, which is already uppercase and accent-free.
    private static readonly HashSet<string> Connectives = new(StringComparer.Ordinal)
    {
        "A", "O", "AS", "OS", "E", "DE", "DA", "DO", "DAS", "DOS",
        "EM", "NA", "NO", "NAS", "NOS", "PARA", "COM",
    };

    private CourseCode(string baseCode, string value)
    {
        BaseCode = baseCode;
        Value = value;
    }

    /// <summary>The code without any sequence suffix, such as <c>EM2026</c>.</summary>
    public string BaseCode { get; }

    /// <summary>The full code, such as <c>EM2026</c> or <c>EM2026-2</c>.</summary>
    public string Value { get; }

    public static CourseCode Generate(CourseName name, int year)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 1000);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999);

        var relevantWords = name.Normalized
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(IsRelevantWord)
            .ToList();

        var prefix = relevantWords.Count switch
        {
            0 => throw InvalidCourseNameException.WithoutRelevantWord(),
            1 => FirstLetters(relevantWords[0], SingleWordPrefixLength),
            _ => string.Concat(relevantWords.Select(word => FirstLetters(word, 1))),
        };

        var baseCode = prefix + year.ToString(CultureInfo.InvariantCulture);
        return new CourseCode(baseCode, baseCode);
    }

    /// <summary>
    /// Rebuilds a code that is already stored, keeping it unchanged.
    /// Only for stored data; new codes come from <see cref="Generate"/>.
    /// </summary>
    public static CourseCode Restore(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        // Base codes contain only letters and digits, so the first separator always starts the suffix.
        var baseCode = value.Split(SequenceSeparator)[0];
        return new CourseCode(baseCode, value);
    }

    /// <summary>Returns <c>BASE-n</c>; sequences start at 2 because the base code itself is the first one.</summary>
    public CourseCode WithSequence(int sequence)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, FirstSuffixedSequence);

        var value = $"{BaseCode}{SequenceSeparator}{sequence.ToString(CultureInfo.InvariantCulture)}";
        return new CourseCode(BaseCode, value);
    }

    public override string ToString() => Value;

    private static bool IsRelevantWord(string word) =>
        word.Any(char.IsLetter) && !Connectives.Contains(word);

    private static string FirstLetters(string word, int count) =>
        new(word.Where(char.IsLetter).Take(count).ToArray());
}
