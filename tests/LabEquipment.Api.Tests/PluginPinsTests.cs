using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabEquipment.Api.Tests;

/// <summary>The plugins the project is configured with stay pinned to exact commits.</summary>
public sealed partial class PluginPinsTests
{
    private const string Marketplace = ".claude/marketplace/.claude-plugin/marketplace.json";
    private const string Settings = ".claude/settings.json";

    [GeneratedRegex("^[0-9a-f]{40}$")]
    private static partial Regex FullSha();

    private static JsonElement ReadRepositoryJson(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "FilieraiRefCrud.slnx")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return JsonDocument.Parse(File.ReadAllText(Path.Combine(directory.FullName, relativePath))).RootElement;
    }

    [Fact]
    public void Every_plugin_of_the_project_marketplace_is_pinned_to_a_full_commit_sha()
    {
        var plugins = ReadRepositoryJson(Marketplace).GetProperty("plugins").EnumerateArray().ToList();

        Assert.NotEmpty(plugins);
        Assert.All(plugins, plugin =>
        {
            var source = plugin.GetProperty("source");
            Assert.Equal("github", source.GetProperty("source").GetString());
            Assert.Matches(FullSha(), source.GetProperty("sha").GetString());
        });
    }

    [Fact]
    public void Every_enabled_plugin_comes_from_the_project_marketplace()
    {
        var marketplace = ReadRepositoryJson(Marketplace);
        var name = marketplace.GetProperty("name").GetString();
        var listed = marketplace.GetProperty("plugins").EnumerateArray()
            .Select(p => $"{p.GetProperty("name").GetString()}@{name}")
            .Order();

        var enabled = ReadRepositoryJson(Settings).GetProperty("enabledPlugins").EnumerateObject()
            .Where(p => p.Value.GetBoolean())
            .Select(p => p.Name)
            .Order();

        Assert.Equal(listed, enabled);
    }
}
