using System.Globalization;
using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.Repositories;
using BasicSchoolSystem.Domain.ValueObjects;
using Dapper;
using Microsoft.Data.Sqlite;

namespace BasicSchoolSystem.Infrastructure.Persistence.Repositories;

public sealed class CourseRepository(IDbConnectionFactory connectionFactory) : ICourseRepository
{
    private const int SqliteConstraintUniqueErrorCode = 2067;
    private const string RoundTripDateFormat = "O";

    private const string ExistsByNormalizedNameSql = """
        SELECT EXISTS (SELECT 1 FROM course WHERE normalized_name = @NormalizedName);
        """;

    // The base code counts as sequence 1; BASE-N counts as N. NULL when the base code is free.
    private const string HighestCodeSequenceSql = """
        SELECT MAX(CASE WHEN code = @BaseCode THEN 1
                        ELSE CAST(SUBSTR(code, LENGTH(@BaseCode) + 2) AS INTEGER) END)
        FROM course
        WHERE code = @BaseCode OR code LIKE @BaseCode || '-%';
        """;

    private const string InsertCourseSql = """
        INSERT INTO course (
            code, name, normalized_name, education_level_id, duration_in_periods,
            period_type_id, description, is_active, created_at)
        VALUES (
            @Code, @Name, @NormalizedName, @EducationLevelId, @DurationInPeriods,
            @PeriodTypeId, @Description, @IsActive, @CreatedAt);
        SELECT last_insert_rowid();
        """;

    // normalized_name is uppercase and accent-free, so the order ignores case and accents.
    private const string ListCoursesSql = """
        SELECT id                  AS Id,
               code                AS Code,
               name                AS Name,
               education_level_id  AS EducationLevelId,
               duration_in_periods AS DurationInPeriods,
               period_type_id      AS PeriodTypeId,
               description         AS Description,
               is_active           AS IsActive,
               created_at          AS CreatedAt
        FROM course
        ORDER BY normalized_name;
        """;

    public async Task<bool> ExistsByNormalizedNameAsync(
        string normalizedName,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
            ExistsByNormalizedNameSql,
            new { NormalizedName = normalizedName },
            cancellationToken: cancellationToken));
    }

    public async Task<int?> GetHighestCodeSequenceAsync(
        string baseCode,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<int?>(new CommandDefinition(
            HighestCodeSequenceSql,
            new { BaseCode = baseCode },
            cancellationToken: cancellationToken));
    }

    public async Task<int> AddAsync(Course course, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(course);

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var courseId = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                InsertCourseSql,
                new
                {
                    Code = course.Code.Value,
                    Name = course.Name.Value,
                    NormalizedName = course.Name.Normalized,
                    EducationLevelId = (int)course.EducationLevel,
                    course.DurationInPeriods,
                    PeriodTypeId = (int)course.PeriodType,
                    course.Description,
                    course.IsActive,
                    CreatedAt = course.CreatedAt.ToString(RoundTripDateFormat, CultureInfo.InvariantCulture),
                },
                transaction,
                cancellationToken: cancellationToken));

            await transaction.CommitAsync(cancellationToken);
            return courseId;
        }
        catch (SqliteException exception) when (exception.SqliteExtendedErrorCode == SqliteConstraintUniqueErrorCode)
        {
            throw new DuplicateCourseException(course.Name.Value);
        }
    }

    public async Task<IReadOnlyList<Course>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<CourseRow>(new CommandDefinition(
            ListCoursesSql,
            cancellationToken: cancellationToken));

        return rows.Select(ToCourse).ToList();
    }

    private static Course ToCourse(CourseRow row) =>
        Course.Restore(
            row.Id,
            CourseCode.Restore(row.Code),
            CourseName.Create(row.Name),
            (EducationLevel)row.EducationLevelId,
            row.DurationInPeriods,
            (PeriodType)row.PeriodTypeId,
            row.Description,
            row.IsActive,
            DateTimeOffset.ParseExact(row.CreatedAt, RoundTripDateFormat, CultureInfo.InvariantCulture));

    // Settable properties let Dapper convert SQLite's Int64 values; constructor parameters would need exact types.
    private sealed class CourseRow
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int EducationLevelId { get; set; }

        public int DurationInPeriods { get; set; }

        public int PeriodTypeId { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public string CreatedAt { get; set; } = string.Empty;
    }
}
