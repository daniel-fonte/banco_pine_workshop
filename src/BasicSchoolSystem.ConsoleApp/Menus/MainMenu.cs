namespace BasicSchoolSystem.ConsoleApp.Menus;

public sealed class MainMenu(CourseMenu courseMenu, ConsolePrompt prompt, TextWriter output)
{
    private const string RegisterCourseOption = "1";
    private const string ListCoursesOption = "2";
    private const string ExitOption = "0";

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        while (true)
        {
            output.WriteLine("\n=== Basic School System ===");
            output.WriteLine($"{RegisterCourseOption} - Register course");
            output.WriteLine($"{ListCoursesOption} - List courses");
            output.WriteLine($"{ExitOption} - Exit");

            var option = prompt.ReadText("Choose an option")?.Trim();
            switch (option)
            {
                case null or ExitOption:
                    return;
                case RegisterCourseOption:
                    await courseMenu.RegisterAsync(cancellationToken);
                    break;
                case ListCoursesOption:
                    await courseMenu.ListAsync(cancellationToken);
                    break;
                default:
                    output.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
