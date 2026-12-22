using BasicSchoolSystem.Domain.Entities;

namespace BasicSchoolSystem.Domain.Repositories;

public interface ICourseRepository
{
    /// <summary>Whether a course with this <see cref="ValueObjects.CourseName.Normalized"/> name exists.</summary>
    Task<bool> ExistsByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default);

    /// <summary>
    /// The highest sequence already used with <paramref name="baseCode"/>: <c>null</c> when the base code is free,
    /// <c>1</c> when only the base code itself is used, and <c>N</c> when <c>BASE-N</c> is the highest suffix.
    /// </summary>
    Task<int?> GetHighestCodeSequenceAsync(string baseCode, CancellationToken cancellationToken = default);

    /// <summary>Stores the course and returns its new id.</summary>
    /// <exception cref="Exceptions.DuplicateCourseException">The code or the normalized name is already used.</exception>
    Task<int> AddAsync(Course course, CancellationToken cancellationToken = default);

    /// <summary>All courses, in ascending order of normalized name.</summary>
    Task<IReadOnlyList<Course>> ListAsync(CancellationToken cancellationToken = default);
}
