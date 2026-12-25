using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PoBBridge.Services;

var builder = Host.CreateApplicationBuilder();
builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

string? useSamples = Environment.GetEnvironmentVariable("POB_USE_SAMPLES");
string? path = Environment.GetEnvironmentVariable("POB_BUILDS_PATH");

var buildsFolder = PoBBuildsFolderResolver.GetBuildsPath(path, useSamples);

if (buildsFolder.Warning is not null)
    Console.Error.WriteLine(buildsFolder.Warning);

builder
    .Services.AddSingleton(new PoBBuildService(buildsFolder))
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
