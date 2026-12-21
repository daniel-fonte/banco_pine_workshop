namespace BasicSchoolSystem.Application.Tests.TestDoubles;

/// <summary>A clock that always returns the same instant, in UTC, so tests never depend on wall-clock time.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => now;
}
