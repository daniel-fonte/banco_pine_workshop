using BasicSchoolSystem.Application.DTOs;

namespace BasicSchoolSystem.Application.UseCases.CreateCourse;

public interface ICreateCourseUseCase
{
    /// <summary>Registers a course and returns it with its generated code.</summary>
    /// <exception cref="Domain.Exceptions.DomainException">The input breaks a course rule or the course already exists.</exception>
    Task<CreateCourseOutput> ExecuteAsync(CreateCourseInput input, CancellationToken cancellationToken = default);
}
