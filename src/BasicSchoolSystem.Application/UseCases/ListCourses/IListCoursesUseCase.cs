using BasicSchoolSystem.Application.DTOs;

namespace BasicSchoolSystem.Application.UseCases.ListCourses;

public interface IListCoursesUseCase
{
    /// <summary>Returns every registered course, active or not, in alphabetical order.</summary>
    Task<IReadOnlyList<CourseListItem>> ExecuteAsync(CancellationToken cancellationToken = default);
}
