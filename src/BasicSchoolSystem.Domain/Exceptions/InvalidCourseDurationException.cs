namespace BasicSchoolSystem.Domain.Exceptions;

public sealed class InvalidCourseDurationException : DomainException
{
    public InvalidCourseDurationException(int durationInPeriods)
        : base($"The course duration must be greater than zero (received {durationInPeriods}).")
    {
        DurationInPeriods = durationInPeriods;
    }

    public int DurationInPeriods { get; }
}
