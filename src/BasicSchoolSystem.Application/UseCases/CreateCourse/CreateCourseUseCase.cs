using BasicSchoolSystem.Application.DTOs;
using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.Repositories;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.Application.UseCases.CreateCourse;

public sealed class CreateCourseUseCase(ICourseRepository courseRepository, TimeProvider timeProvider)
    : ICreateCourseUseCase
{
    public async Task<CreateCourseOutput> ExecuteAsync(
        CreateCourseInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var courseName = CourseName.Create(input.Name);

        if (await courseRepository.ExistsByNormalizedNameAsync(courseName.Normalized, cancellationToken))
        {
            throw new DuplicateCourseException(courseName.Value);
        }

        var now = timeProvider.GetLocalNow();
        var code = await ResolveUniqueCodeAsync(courseName, now.Year, cancellationToken);

        var course = Course.Create(
            courseName,
            input.EducationLevel,
            input.DurationInPeriods,
            input.PeriodType,
            input.Description,
            code,
            now);

        var courseId = await courseRepository.AddAsync(course, cancellationToken);

        return new CreateCourseOutput(courseId, course.Code.Value, course.Name.Value);
    }

    private async Task<CourseCode> ResolveUniqueCodeAsync(
        CourseName courseName,
        int year,
        CancellationToken cancellationToken)
    {
        var baseCode = CourseCode.Generate(courseName, year);
        var highestSequence = await courseRepository.GetHighestCodeSequenceAsync(baseCode.Value, cancellationToken);

        return highestSequence is null ? baseCode : baseCode.WithSequence(highestSequence.Value + 1);
    }
}
