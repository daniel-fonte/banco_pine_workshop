using BasicSchoolSystem.Application.UseCases.CreateCourse;
using BasicSchoolSystem.Application.UseCases.ListCourses;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BasicSchoolSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddTransient<ICreateCourseUseCase, CreateCourseUseCase>();
        services.AddTransient<IListCoursesUseCase, ListCoursesUseCase>();

        return services;
    }
}
