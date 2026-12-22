using BasicSchoolSystem.Application.DTOs;
using BasicSchoolSystem.Domain.Entities;
using BasicSchoolSystem.Domain.Repositories;

namespace BasicSchoolSystem.Application.UseCases.ListCourses;

public sealed class ListCoursesUseCase(ICourseRepository courseRepository) : IListCoursesUseCase
{
    public async Task<IReadOnlyList<CourseListItem>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var courses = await courseRepository.ListAsync(cancellationToken);

        return courses.Select(ToListItem).ToList();
    }

    private static CourseListItem ToListItem(Course course) =>
        new(
            course.Code.Value,
            course.Name.Value,
            course.EducationLevel,
            course.DurationInPeriods,
            course.PeriodType,
            course.IsActive);
}
