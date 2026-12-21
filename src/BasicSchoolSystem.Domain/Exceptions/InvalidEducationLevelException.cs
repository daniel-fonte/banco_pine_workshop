namespace BasicSchoolSystem.Domain.Exceptions;

public sealed class InvalidEducationLevelException : DomainException
{
    public InvalidEducationLevelException(int educationLevelId)
        : base($"The education level is invalid (received {educationLevelId}).")
    {
        EducationLevelId = educationLevelId;
    }

    public int EducationLevelId { get; }
}
