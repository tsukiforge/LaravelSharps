using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;

namespace LaravelSharp.CLI.Tests;

public sealed class CliTests
{
    [Fact]
    public async Task About_Command_Returns_Zero()
    {
        var result = await RunCliAsync("about");
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("LaravelSharp v0.1", result.StandardOutput);
    }

    [Fact]
    public async Task New_Command_Generates_Valid_Project()
    {
        var repoRoot = FindRepositoryRoot();
        var appName = "CliSmoke_" + Guid.NewGuid().ToString("N");
        try
        {
            var create = await RunCliAsync($"new {appName}", repoRoot);
            Assert.Equal(0, create.ExitCode);

            var project = Path.Combine(repoRoot, appName, $"{appName}.csproj");
            Assert.True(File.Exists(project));
            Assert.True(File.Exists(Path.Combine(repoRoot, appName, "Program.cs")));
            Assert.True(File.Exists(Path.Combine(repoRoot, appName, "Views", "Welcome.html")));
            Assert.True(File.Exists(Path.Combine(repoRoot, appName, "wwwroot", "css", "app.css")));

            var build = await RunDotNetAsync($"build \"{project}\"", repoRoot);
            Assert.Equal(0, build.ExitCode);
            Assert.DoesNotContain("error CS", build.StandardOutput + build.StandardError);
        }
        finally
        {
            var target = Path.Combine(repoRoot, appName);
            if (Directory.Exists(target))
                Directory.Delete(target, recursive: true);
        }
    }

    [Fact]
    public async Task RouteList_Returns_Zero()
    {
        var result = await RunCliAsync("route:list");
        Assert.Equal(0, result.ExitCode);
    }

    [Fact]
    public async Task Serve_Command_Registers_Host_And_Port_Options()
    {
        var result = await RunCliAsync("serve --help");
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("--host", result.StandardOutput);
        Assert.Contains("--port", result.StandardOutput);
    }

    [Fact]
    public async Task Serve_Command_Starts_Application_On_Custom_Port()
    {
        var repoRoot = FindRepositoryRoot();
        var appName = "ServeSmoke_" + Guid.NewGuid().ToString("N");
        var port = GetFreePort();
        try
        {
            var create = await RunCliAsync($"new {appName}", repoRoot);
            Assert.Equal(0, create.ExitCode);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"run --project \"{Path.Combine(repoRoot, "tools/LaravelSharp.CLI/LaravelSharp.CLI.csproj")}\" -- serve --project \"{Path.Combine(repoRoot, appName, appName + ".csproj")}\" --host 127.0.0.1 --port {port}",
                WorkingDirectory = repoRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            using var server = Process.Start(startInfo)
                ?? throw new InvalidOperationException("Failed to start Sharps serve.");

            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            string? body = null;
            string? mediaType = null;
            for (var attempt = 0; attempt < 300; attempt++)
            {
                try
                {
                    using var response = await client.GetAsync($"http://127.0.0.1:{port}/");
                    body = await response.Content.ReadAsStringAsync();
                    mediaType = response.Content.Headers.ContentType?.MediaType;
                    break;
                }
                catch (HttpRequestException)
                {
                    await Task.Delay(100);
                }
            }

            Assert.Contains("LaravelSharp", body);
            Assert.Equal("text/html", mediaType);
            if (!server.HasExited)
            {
                server.Kill(entireProcessTree: true);
                await server.WaitForExitAsync();
            }
        }
        finally
        {
            var target = Path.Combine(repoRoot, appName);
            if (Directory.Exists(target))
                Directory.Delete(target, recursive: true);
        }
    }

    [Fact]
    public async Task Serve_Command_Returns_Error_When_Port_Is_In_Use()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        try
        {
            var result = await RunCliAsync($"serve --port {port}");
            Assert.Equal(2, result.ExitCode);
            Assert.Contains("already in use", result.StandardError);
        }
        finally
        {
            listener.Stop();
        }
    }

    private static async Task<ProcessResult> RunCliAsync(string arguments, string? workingDirectory = null)
    {
        var repoRoot = FindRepositoryRoot();
        return await RunProcessAsync(
            "dotnet",
            $"run --project \"{Path.Combine(repoRoot, "tools/LaravelSharp.CLI/LaravelSharp.CLI.csproj")}\" -- {arguments}",
            workingDirectory ?? repoRoot);
    }

    private static async Task<ProcessResult> RunDotNetAsync(string arguments, string workingDirectory)
    {
        return await RunProcessAsync("dotnet", arguments, workingDirectory);
    }

    private static async Task<ProcessResult> RunProcessAsync(
        string fileName,
        string arguments,
        string workingDirectory)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Failed to start process.");
        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return new ProcessResult(process.ExitCode, output, error);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "LaravelSharp.sln")))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new DirectoryNotFoundException("Repository root was not found.");
    }

    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private sealed record ProcessResult(int ExitCode, string StandardOutput, string StandardError);
}
