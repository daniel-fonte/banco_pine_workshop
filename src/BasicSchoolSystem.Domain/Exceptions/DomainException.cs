namespace BasicSchoolSystem.Domain.Exceptions;

/// <summary>Base type for every business rule violation raised by the Domain.</summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }
}
