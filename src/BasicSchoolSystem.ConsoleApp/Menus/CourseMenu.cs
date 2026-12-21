using BasicSchoolSystem.Application.DTOs;
using BasicSchoolSystem.Application.UseCases.CreateCourse;
using BasicSchoolSystem.ConsoleApp.Views;
using BasicSchoolSystem.Domain.Exceptions;
using BasicSchoolSystem.Domain.ValueObjects;

namespace BasicSchoolSystem.ConsoleApp.Menus;

public sealed class CourseMenu(ICreateCourseUseCase createCourseUseCase, ConsolePrompt prompt, CourseView view)
{
    private static readonly IReadOnlySet<int> PeriodTypeIds =
        Enum.GetValues<PeriodType>().Select(periodType => (int)periodType).ToHashSet();

    public async Task RegisterAsync(CancellationToken cancellationToken = default)
    {
        var input = ReadCreateCourseInput();
        if (input is null)
        {
            return;
        }

        try
        {
            var createdCourse = await createCourseUseCase.ExecuteAsync(input, cancellationToken);
            view.ShowCreated(createdCourse);
        }
        catch (DomainException exception)
        {
            view.ShowError(exception.Message);
        }
    }

    private CreateCourseInput? ReadCreateCourseInput()
    {
        view.ShowRegistrationHeader();

        var name = prompt.ReadText("Name");
        if (name is null)
        {
            return null;
        }

        view.ShowEducationLevelOptions();
        var educationLevelId = prompt.ReadNumber("Education level");
        if (educationLevelId is null)
        {
            return null;
        }

        var durationInPeriods = prompt.ReadNumber("Duration (number of periods)");
        if (durationInPeriods is null)
        {
            return null;
        }

        view.ShowPeriodTypeOptions();
        var periodTypeId = prompt.ReadOption("Period type", PeriodTypeIds);
        if (periodTypeId is null)
        {
            return null;
        }

        var description = prompt.ReadText("Description (optional)");

        return new CreateCourseInput(
            name,
            (EducationLevel)educationLevelId.Value,
            durationInPeriods.Value,
            (PeriodType)periodTypeId.Value,
            description);
    }
}
