using System.CommandLine;
using System.Diagnostics;

var root = new RootCommand("LaravelSharp - the elegance of Laravel, powered by C#");

var newCommand = new Command("new", "Create a new LaravelSharp project");
var newName = new Argument<string>("name") { Description = "Project name" };
var templateOption = new Option<string>("--template", "-t")
{
    Description = "Template: web, api, or minimal",
    DefaultValueFactory = _ => "web"
};
newCommand.Arguments.Add(newName);
newCommand.Options.Add(templateOption);
newCommand.SetAction(parseResult =>
{
    var name = parseResult.GetValue(newName);
    var template = parseResult.GetValue(templateOption);
    return Task.FromResult(CreateProject(name ?? "MyApp", template ?? "web"));
});

var serveCommand = new Command("serve", "Run the development server");
var serveUrls = new Option<string?>("--urls")
{
    Description = "URL(s) to bind, for example http://127.0.0.1:5092"
};
var serveProject = new Option<string?>("--project")
{
    Description = "Path to the project file or project directory"
};
serveCommand.Options.Add(serveUrls);
serveCommand.Options.Add(serveProject);
serveCommand.SetAction(parseResult =>
{
    var urls = parseResult.GetValue(serveUrls);
    var project = parseResult.GetValue(serveProject);
    var arguments = new List<string> { "run" };
    if (!string.IsNullOrWhiteSpace(project))
    {
        arguments.Add("--project");
        arguments.Add(project);
    }

    if (!string.IsNullOrWhiteSpace(urls))
    {
        arguments.Add("--");
        arguments.Add("--urls");
        arguments.Add(urls);
    }

    var startInfo = new ProcessStartInfo
    {
        FileName = "dotnet",
        UseShellExecute = false
    };
    foreach (var argument in arguments)
        startInfo.ArgumentList.Add(argument);

    var process = Process.Start(startInfo);
    process?.WaitForExit();
    return Task.FromResult(process?.ExitCode ?? 1);
});

var makeController = new Command("make:controller", "Generate a controller");
var controllerName = new Argument<string>("name");
makeController.Arguments.Add(controllerName);
makeController.SetAction(parseResult =>
{
    GenerateController(parseResult.GetValue(controllerName) ?? "HomeController");
    return Task.FromResult(0);
});

var makeModel = new Command("make:model", "Generate a model");
var modelName = new Argument<string>("name");
makeModel.Arguments.Add(modelName);
makeModel.SetAction(parseResult =>
{
    GenerateModel(parseResult.GetValue(modelName) ?? "User");
    return Task.FromResult(0);
});

var makeMigration = new Command("make:migration", "Generate a migration");
var migrationName = new Argument<string>("name");
makeMigration.Arguments.Add(migrationName);
makeMigration.SetAction(parseResult =>
{
    Console.WriteLine($"Migration generation is pending in Phase 2: {migrationName.Name}");
    return Task.FromResult(1);
});

var migrate = new Command("migrate", "Run migrations");
migrate.SetAction(_ =>
{
    Console.WriteLine("Database migrations are pending in Phase 2.");
    return Task.FromResult(1);
});

var rollback = new Command("migrate:rollback", "Rollback migrations");
rollback.SetAction(_ =>
{
    Console.WriteLine("Database migrations are pending in Phase 2.");
    return Task.FromResult(1);
});

var routeList = new Command("route:list", "List registered routes");
routeList.SetAction(_ =>
{
    Console.WriteLine("Route discovery at the CLI boundary is pending.");
    return Task.FromResult(0);
});

var about = new Command("about", "Show LaravelSharp information");
about.SetAction(_ =>
{
    Console.WriteLine("LaravelSharp v0.1");
    Console.WriteLine("Runtime: .NET 10");
    Console.WriteLine("Architecture: Modular monorepo");
    return Task.FromResult(0);
});

root.Subcommands.Add(newCommand);
root.Subcommands.Add(serveCommand);
root.Subcommands.Add(makeController);
root.Subcommands.Add(makeModel);
root.Subcommands.Add(makeMigration);
root.Subcommands.Add(migrate);
root.Subcommands.Add(rollback);
root.Subcommands.Add(routeList);
root.Subcommands.Add(about);

return await root.Parse(args).InvokeAsync();

static int CreateProject(string name, string template)
{
    if (template is not ("web" or "api" or "minimal"))
    {
        Console.Error.WriteLine("Template must be web, api, or minimal.");
        return 2;
    }

    var target = Path.Combine(Directory.GetCurrentDirectory(), name);
    if (Directory.Exists(target))
    {
        Console.Error.WriteLine($"Directory '{target}' already exists.");
        return 2;
    }

    Directory.CreateDirectory(target);
    File.WriteAllText(Path.Combine(target, "Program.cs"), """
using LaravelSharp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLaravelSharpHttp();

var app = builder.Build();
app.UseLaravelSharpHttp();
LaravelSharp.Route.Get("/", () => Response.Text("Hello from LaravelSharp!"));
app.MapLaravelSharpRoutes();
app.Run();
""");
    var repoRoot = FindRepositoryRoot(Directory.GetCurrentDirectory());
    var projectReferences = repoRoot is null
        ? ""
        : $$"""
  <ItemGroup>
    <ProjectReference Include="{{EscapeProjectReference(Path.GetRelativePath(target, Path.Combine(repoRoot, "src/LaravelSharp.Core/LaravelSharp.Core.csproj")))}}" />
    <ProjectReference Include="{{EscapeProjectReference(Path.GetRelativePath(target, Path.Combine(repoRoot, "src/LaravelSharp.Http/LaravelSharp.Http.csproj")))}}" />
    <ProjectReference Include="{{EscapeProjectReference(Path.GetRelativePath(target, Path.Combine(repoRoot, "src/LaravelSharp.Routing/LaravelSharp.Routing.csproj")))}}" />
  </ItemGroup>
""";

    File.WriteAllText(Path.Combine(target, $"{name}.csproj"), $$"""
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
{{projectReferences}}
</Project>
""");

    Console.WriteLine($"Created LaravelSharp {template} project '{name}'.");
    Console.WriteLine($"Run: cd {name} && dotnet run");
    return 0;
}

static void GenerateController(string name)
{
    Directory.CreateDirectory("Controllers");
    var className = name.EndsWith("Controller", StringComparison.Ordinal) ? name : name + "Controller";
    File.WriteAllText(Path.Combine("Controllers", $"{className}.cs"), $$"""
namespace MyApp.Controllers;

public sealed class {{className}}
{
}
""");
    Console.WriteLine($"Created Controllers/{className}.cs");
}

static void GenerateModel(string name)
{
    Directory.CreateDirectory("Models");
    File.WriteAllText(Path.Combine("Models", $"{name}.cs"), $$"""
namespace MyApp.Models;

public sealed class {{name}}
{
}
""");
    Console.WriteLine($"Created Models/{name}.cs");
}

static string? FindRepositoryRoot(string start)
{
    var current = new DirectoryInfo(start);
    while (current is not null)
    {
        if (File.Exists(Path.Combine(current.FullName, "LaravelSharp.sln")))
            return current.FullName;
        current = current.Parent;
    }

    return null;
}

static string EscapeProjectReference(string path) =>
    path.Replace("\\", "/");
