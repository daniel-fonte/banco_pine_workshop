namespace BasicSchoolSystem.Domain.Exceptions;

public sealed class DuplicateCourseException : DomainException
{
    public DuplicateCourseException(string courseName)
        : base($"The course '{courseName}' already exists.")
    {
        CourseName = courseName;
    }

    public string CourseName { get; }
}
