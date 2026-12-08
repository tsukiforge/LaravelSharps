namespace LaravelSharp;

public static class WelcomePage
{
    private const string StylesheetLink = "<link rel=\"stylesheet\" href=\"/css/app.css\">";

    public static string Render()
    {
        var html = ReadResource("LaravelSharp.Website.Welcome.html");
        var css = ReadResource("LaravelSharp.Website.app.css");
        return html.Replace(StylesheetLink, $"<style>\n{css}\n</style>", StringComparison.Ordinal);
    }

    private static string ReadResource(string resourceName)
    {
        using var stream = typeof(WelcomePage).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded website asset '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
