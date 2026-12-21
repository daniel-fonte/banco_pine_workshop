namespace BasicSchoolSystem.Domain.Exceptions;

public sealed class InvalidCourseNameException : DomainException
{
    private InvalidCourseNameException(string message)
        : base(message)
    {
    }

    public static InvalidCourseNameException Required() =>
        new("The course name is required.");

    public static InvalidCourseNameException TooLong(int maxLength) =>
        new($"The course name must be at most {maxLength} characters long.");

    public static InvalidCourseNameException WithoutRelevantWord() =>
        new("The course name must contain at least one word.");
}
