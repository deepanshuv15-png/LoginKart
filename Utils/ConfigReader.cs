using System.Text.Json;

namespace LoginKart.Tests.Utils;

public static class ConfigReader
{
    private static readonly JsonElement _root =
        JsonDocument.Parse(File.ReadAllText("appsettings.json")).RootElement;

    public static string BaseUrl => _root.GetProperty("BaseUrl").GetString()!;
    public static string Browser => _root.GetProperty("Browser").GetString()!;
    public static int Timeout  => _root.GetProperty("TimeoutSeconds").GetInt32();
}