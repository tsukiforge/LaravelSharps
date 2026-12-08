using System.CommandLine;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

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
var serveHost = new Option<string>("--host")
{
    Description = "Host to bind",
    DefaultValueFactory = _ => "localhost"
};
var servePort = new Option<int>("--port")
{
    Description = "Port to bind",
    DefaultValueFactory = _ => 8000
};
var serveProject = new Option<string?>("--project")
{
    Description = "Path to the project file or project directory"
};
serveCommand.Options.Add(serveUrls);
serveCommand.Options.Add(serveProject);
serveCommand.Options.Add(serveHost);
serveCommand.Options.Add(servePort);
serveCommand.SetAction(async parseResult =>
{
    var urls = parseResult.GetValue(serveUrls);
    var project = parseResult.GetValue(serveProject);
    var host = parseResult.GetValue(serveHost) ?? "localhost";
    var port = parseResult.GetValue(servePort);

    if (!TryGetBindUrl(urls, host, port, out var bindUrl, out var error))
    {
        Console.Error.WriteLine(error);
        return 2;
    }

    var projectPath = ResolveServeProject(project);
    if (projectPath is null)
    {
        Console.Error.WriteLine(
            "No runnable LaravelSharp project was found. Use --project <path> or run this command inside a project.");
        return 2;
    }

    if (!IsServerPortAvailable(bindUrl, out var conflictError))
    {
        Console.Error.WriteLine(conflictError);
        return 2;
    }

    var arguments = new List<string>
    {
        "run",
        "--project",
        projectPath,
        "--",
        "--urls",
        bindUrl
    };

    Console.WriteLine();
    Console.WriteLine("  LaravelSharp Framework");
    Console.WriteLine();
    Console.WriteLine("  Version: 0.1.0");
    Console.WriteLine();
    Console.WriteLine($"  Local:   {bindUrl}");
    Console.WriteLine();
    Console.WriteLine("  Server is running...");
    Console.WriteLine("  Press Ctrl+C to stop.");
    Console.WriteLine();

    var startInfo = new ProcessStartInfo
    {
        FileName = "dotnet",
        UseShellExecute = false,
        WorkingDirectory = Directory.GetCurrentDirectory()
    };
    foreach (var argument in arguments)
        startInfo.ArgumentList.Add(argument);

    try
    {
        using var process = Process.Start(startInfo);
        if (process is null)
        {
            Console.Error.WriteLine("Unable to start the LaravelSharp development server.");
            return 1;
        }

        await process.WaitForExitAsync();
        if (process.ExitCode != 0)
        {
            Console.Error.WriteLine(
                $"The development server stopped with exit code {process.ExitCode}. " +
                "The port may be in use or the project may fail to start.");
            return process.ExitCode;
        }
        return 0;
    }
    catch (Exception exception) when (
        exception is InvalidOperationException or System.ComponentModel.Win32Exception)
    {
        Console.Error.WriteLine($"Unable to start server: {exception.Message}");
        return 1;
    }
});

var makeController = new Command("make:controller", "Generate a controller");
var controllerName = new Argument<string>("name");
makeController.Arguments.Add(controllerName);
makeController.SetAction(parseResult =>
{
    return Task.FromResult(
        GenerateController(parseResult.GetValue(controllerName) ?? "HomeController"));
});

var makeModel = new Command("make:model", "Generate a model");
var modelName = new Argument<string>("name");
makeModel.Arguments.Add(modelName);
makeModel.SetAction(parseResult =>
{
    return Task.FromResult(
        GenerateModel(parseResult.GetValue(modelName) ?? "User"));
});

var makeMigration = new Command("make:migration", "Generate a migration");
var migrationName = new Argument<string>("name");
makeMigration.Arguments.Add(migrationName);
makeMigration.SetAction(parseResult =>
{
    var name = parseResult.GetValue(migrationName) ?? "create_table";
    Console.WriteLine($"Migration generation is pending in Phase 2: {name}");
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
    var routes = DiscoverRoutes(Directory.GetCurrentDirectory());
    if (routes.Count == 0)
    {
        Console.WriteLine("No LaravelSharp routes found in the current project.");
        return Task.FromResult(0);
    }

    Console.WriteLine("Method\tPattern");
    foreach (var route in routes)
        Console.WriteLine(route);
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

    if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
        name is "." or ".." ||
        name.Contains('/') ||
        name.Contains('\\'))
    {
        Console.Error.WriteLine("Project name must be a valid file-system directory name.");
        return 2;
    }

    var target = Path.Combine(Directory.GetCurrentDirectory(), name);
    if (Directory.Exists(target))
    {
        Console.Error.WriteLine($"Directory '{target}' already exists.");
        return 2;
    }

    Directory.CreateDirectory(target);
    Directory.CreateDirectory(Path.Combine(target, "Controllers"));
    Directory.CreateDirectory(Path.Combine(target, "Models"));
    var program = template switch
    {
        "api" => """
using LaravelSharp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLaravelSharpHttp();

var app = builder.Build();
app.UseLaravelSharpHttp();
LaravelSharp.Route.Get("/health", () => Response.Json(new
{
    status = "ok",
    framework = "LaravelSharp"
}));
app.MapLaravelSharpRoutes();
app.Run();
""",
        "minimal" => """
using LaravelSharp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapLaravelSharpRoutes();
app.Run();
""",
        _ => """
using LaravelSharp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLaravelSharpHttp();

var app = builder.Build();
app.UseLaravelSharpHttp();
app.UseStaticFiles();
LaravelSharp.Route.Get("/", async () =>
{
    var file = Path.Combine(app.Environment.ContentRootPath, "Views", "Welcome.html");
    return Response.Html(await File.ReadAllTextAsync(file));
});
app.MapLaravelSharpRoutes();
app.Run();
"""
    };
    File.WriteAllText(Path.Combine(target, "Program.cs"), program);

    if (template == "web")
    {
        Directory.CreateDirectory(Path.Combine(target, "Views"));
        Directory.CreateDirectory(Path.Combine(target, "wwwroot", "css"));
        File.WriteAllText(
            Path.Combine(target, "Views", "Welcome.html"),
            ReadEmbeddedWebsiteAsset("LaravelSharp.CLI.Website.Welcome.html"));
        File.WriteAllText(
            Path.Combine(target, "wwwroot", "css", "app.css"),
            ReadEmbeddedWebsiteAsset("LaravelSharp.CLI.Website.app.css"));
    }

    var repoRoot = FindRepositoryRoot(Directory.GetCurrentDirectory());
    string projectReferences;
    if (repoRoot is not null)
    {
        CopyFrameworkSources(repoRoot, target);
        CopyWebsiteAssets(repoRoot, target);
        projectReferences = $$"""
  <ItemGroup>
    <ProjectReference Include="framework/LaravelSharp.Core/LaravelSharp.Core.csproj" />
    <ProjectReference Include="framework/LaravelSharp.Http/LaravelSharp.Http.csproj" />
    <ProjectReference Include="framework/LaravelSharp.Routing/LaravelSharp.Routing.csproj" />
    <ProjectReference Include="framework/LaravelSharp.Middleware/LaravelSharp.Middleware.csproj" />
  </ItemGroup>
""";
    }
    else
    {
        projectReferences = "";
        Console.Error.WriteLine(
            "Warning: LaravelSharp framework sources were not found. Generated project will not include LaravelSharp APIs.");
    }

    File.WriteAllText(Path.Combine(target, $"{name}.csproj"), $$"""
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <Compile Remove="framework/**/*.cs" />
  </ItemGroup>
{{projectReferences}}
</Project>
""");

    if (template == "web")
    {
        File.WriteAllText(Path.Combine(target, "README.md"), """
# LaravelSharp web project

## Run

```bash
dotnet run
```

## Customize

- `Program.cs`: application startup and route definitions.
- `Views/Welcome.html`: Welcome page HTML and content.
- `wwwroot/css/app.css`: page styling.
- `Controllers/` and `Models/`: add your own application code here.

The generated `framework/` directory contains the framework source snapshot needed
to build this project independently. Avoid editing it for normal UI customization.
""");
    }

    Console.WriteLine($"Created LaravelSharp {template} project '{name}'.");
    Console.WriteLine($"Run: cd {name} && dotnet run");
    return 0;
}

static int GenerateController(string name)
{
    if (!IsValidIdentifier(name))
    {
        Console.Error.WriteLine("Controller name must be a valid C# identifier.");
        return 2;
    }

    Directory.CreateDirectory("Controllers");
    var className = name.EndsWith("Controller", StringComparison.Ordinal) ? name : name + "Controller";
    var file = Path.Combine("Controllers", $"{className}.cs");
    if (File.Exists(file))
    {
        Console.Error.WriteLine($"File '{file}' already exists.");
        return 2;
    }

    File.WriteAllText(Path.Combine("Controllers", $"{className}.cs"), $$"""
using Microsoft.AspNetCore.Http;
using LaravelSharp;

namespace MyApp.Controllers;

public sealed class {{className}}
{
    public IResult Index() => Response.Json(new
    {
        controller = "{{className}}"
    });
}
""");
    Console.WriteLine($"Created Controllers/{className}.cs");
    return 0;
}

static int GenerateModel(string name)
{
    if (!IsValidIdentifier(name))
    {
        Console.Error.WriteLine("Model name must be a valid C# identifier.");
        return 2;
    }

    Directory.CreateDirectory("Models");
    var file = Path.Combine("Models", $"{name}.cs");
    if (File.Exists(file))
    {
        Console.Error.WriteLine($"File '{file}' already exists.");
        return 2;
    }

    File.WriteAllText(file, $$"""
namespace MyApp.Models;

public sealed class {{name}}
{
    public int Id { get; set; }
}
""");
    Console.WriteLine($"Created Models/{name}.cs");
    return 0;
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

static bool IsValidIdentifier(string value)
{
    if (string.IsNullOrWhiteSpace(value) || !char.IsLetter(value[0]) && value[0] != '_')
        return false;
    return value.All(character =>
        char.IsLetterOrDigit(character) || character == '_');
}

static void CopyFrameworkSources(string repoRoot, string target)
{
    var frameworkRoot = Path.Combine(target, "framework");
    Directory.CreateDirectory(frameworkRoot);

    foreach (var projectName in new[]
             {
                 "LaravelSharp.Core",
                 "LaravelSharp.Http",
                 "LaravelSharp.Routing",
                 "LaravelSharp.Middleware"
             })
    {
        var source = Path.Combine(repoRoot, "src", projectName);
        var destination = Path.Combine(frameworkRoot, projectName);
        CopyDirectory(source, destination);
    }
}

static void CopyWebsiteAssets(string repoRoot, string target)
{
    foreach (var relativePath in new[]
             {
                 Path.Combine("Ui", "Welcome.html"),
                 Path.Combine("style", "app.css")
             })
    {
        var source = Path.Combine(repoRoot, "src", "Website", relativePath);
        var destination = Path.Combine(target, "framework", "Website", relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(source, destination, overwrite: true);
    }
}

static string ReadEmbeddedWebsiteAsset(string resourceName)
{
    using var stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
        ?? throw new InvalidOperationException($"Embedded website asset '{resourceName}' was not found.");
    using var reader = new StreamReader(stream);
    return reader.ReadToEnd();
}

static void CopyDirectory(string source, string destination)
{
    Directory.CreateDirectory(destination);
    foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(source, file);
        if (relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Contains("bin") ||
            relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Contains("obj"))
            continue;

        var destinationFile = Path.Combine(destination, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);
        File.Copy(file, destinationFile, overwrite: true);
    }
}

static List<string> DiscoverRoutes(string directory)
{
    var routes = new List<string>();
    foreach (var file in Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
    {
        if (file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") ||
            file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") ||
            file.Contains($"{Path.DirectorySeparatorChar}framework{Path.DirectorySeparatorChar}"))
            continue;

        var source = File.ReadAllText(file);
        foreach (var method in new[] { "Get", "Post", "Put", "Patch", "Delete" })
        {
            var search = $"Route.{method}(\"";
            var index = 0;
            while ((index = source.IndexOf(search, index, StringComparison.Ordinal)) >= 0)
            {
                var start = index + search.Length;
                var end = source.IndexOf('"', start);
                if (end < 0) break;
                var pattern = source[start..end];
                routes.Add($"{method.ToUpperInvariant(),6}\t{pattern}");
                index = end + 1;
            }
        }
    }

    return routes.Distinct(StringComparer.Ordinal).ToList();
}

static bool TryGetBindUrl(
    string? urls,
    string host,
    int port,
    out string bindUrl,
    out string error)
{
    bindUrl = "";
    error = "";

    if (!string.IsNullOrWhiteSpace(urls))
    {
        if (!Uri.TryCreate(urls, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
        {
            error = $"Invalid bind URL '{urls}'. Use an http or https URL.";
            return false;
        }
        if (uri.Port is < 1 or > 65535)
        {
            error = $"Invalid port '{uri.Port}'. Use a port between 1 and 65535.";
            return false;
        }
        bindUrl = $"{uri.Scheme}://{uri.Host}:{uri.Port}";
        return true;
    }

    if (port is < 1 or > 65535)
    {
        error = $"Invalid port '{port}'. Use a port between 1 and 65535.";
        return false;
    }
    if (string.IsNullOrWhiteSpace(host))
    {
        error = "Host cannot be empty.";
        return false;
    }

    bindUrl = $"http://{host}:{port}";
    return true;
}

static string? ResolveServeProject(string? project)
{
    if (!string.IsNullOrWhiteSpace(project))
    {
        var fullPath = Path.GetFullPath(project, Directory.GetCurrentDirectory());
        if (Directory.Exists(fullPath))
            return Directory.EnumerateFiles(fullPath, "*.csproj", SearchOption.TopDirectoryOnly)
                .FirstOrDefault();
        if (File.Exists(fullPath) && fullPath.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
            return fullPath;
        return null;
    }

    var directProjects = Directory.EnumerateFiles(
        Directory.GetCurrentDirectory(), "*.csproj", SearchOption.TopDirectoryOnly).ToArray();
    if (directProjects.Length == 1)
        return directProjects[0];

    var candidates = Directory.EnumerateFiles(
        Directory.GetCurrentDirectory(), "*.csproj", SearchOption.AllDirectories)
        .Where(path =>
        {
            var relative = Path.GetRelativePath(Directory.GetCurrentDirectory(), path);
            return !relative.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
                   !relative.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") &&
                   !relative.Contains($"{Path.DirectorySeparatorChar}framework{Path.DirectorySeparatorChar}") &&
                   !relative.StartsWith("tests", StringComparison.OrdinalIgnoreCase) &&
                   !relative.StartsWith("tools", StringComparison.OrdinalIgnoreCase);
        })
        .ToArray();

    return candidates.FirstOrDefault(path =>
        Path.GetFileNameWithoutExtension(path).Equals("HelloWorld", StringComparison.OrdinalIgnoreCase))
        ?? candidates.FirstOrDefault();
}

static bool IsServerPortAvailable(string bindUrl, out string error)
{
    error = "";
    if (!Uri.TryCreate(bindUrl, UriKind.Absolute, out var uri))
        return true;

    try
    {
        IPAddress address;
        if (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            address = IPAddress.Loopback;
        else if (uri.Host.Equals("0.0.0.0", StringComparison.Ordinal))
            address = IPAddress.Any;
        else
            address = Dns.GetHostAddresses(uri.Host).FirstOrDefault(address =>
                    address.AddressFamily == AddressFamily.InterNetwork ||
                    address.AddressFamily == AddressFamily.InterNetworkV6)
                ?? IPAddress.Loopback;

        var listener = new TcpListener(address, uri.Port);
        listener.Start();
        listener.Stop();
        return true;
    }
    catch (SocketException)
    {
        error = $"Port {uri.Port} is already in use at {uri.Host}. Choose another port with --port.";
        return false;
    }
}
