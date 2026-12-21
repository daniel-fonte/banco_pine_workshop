using BasicSchoolSystem.Application;
using BasicSchoolSystem.Application.Abstractions;
using BasicSchoolSystem.ConsoleApp.Menus;
using BasicSchoolSystem.ConsoleApp.Views;
using BasicSchoolSystem.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services
    .AddSingleton(Console.In)
    .AddSingleton(Console.Out)
    .AddTransient<ConsolePrompt>()
    .AddTransient<CourseView>()
    .AddTransient<CourseMenu>()
    .AddTransient<MainMenu>();

using var host = builder.Build();

await host.Services.GetRequiredService<IDatabaseInitializer>().InitializeAsync();
await host.Services.GetRequiredService<MainMenu>().RunAsync();
