using System.Buffers.Binary;
using System.Text.Json;
using AwesomeAssertions;

namespace Humans.Web.Tests.Views;

/// <summary>A phone browser silently stops offering to install Humans when a manifest icon is missing or mis-sized.</summary>
public class WebManifestTests
{
    [HumansFact]
    public void ManifestIcon_File_MatchesDeclaredSize()
    {
        var root = WebRoot();
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "manifest.webmanifest")));

        var icons = manifest.RootElement.GetProperty("icons").EnumerateArray()
            .Select(i => (Src: i.GetProperty("src").GetString()!, Sizes: i.GetProperty("sizes").GetString()!))
            .ToList();

        icons.Select(i => i.Sizes).Should().Contain(["192x192", "512x512"], "Chrome requires both to install");
        icons.Should().AllSatisfy(i => PngSize(Path.Combine(root, i.Src.TrimStart('/'))).Should().Be(i.Sizes, i.Src));
    }

    // Width and height are the first two fields of a PNG's IHDR chunk, at byte 16.
    private static string PngSize(string path)
    {
        var header = File.ReadAllBytes(path).AsSpan(16, 8);
        return $"{BinaryPrimitives.ReadInt32BigEndian(header)}x{BinaryPrimitives.ReadInt32BigEndian(header[4..])}";
    }

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Humans.slnx")))
            dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? AppContext.BaseDirectory, "src", "Humans.Web", "wwwroot");
    }
}
