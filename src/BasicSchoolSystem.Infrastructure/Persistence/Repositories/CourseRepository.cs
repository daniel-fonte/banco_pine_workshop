using System.Globalization;
using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.Repositories;
using Dapper;
using Microsoft.Data.Sqlite;

namespace BasicSchoolSystem.Infrastructure.Persistence.Repositories;

public sealed class CourseRepository(IDbConnectionFactory connectionFactory) : ICourseRepository
{
    private const int SqliteConstraintUniqueErrorCode = 2067;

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
                    CreatedAt = course.CreatedAt.ToString("O", CultureInfo.InvariantCulture),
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
}
