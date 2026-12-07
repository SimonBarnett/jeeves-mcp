using System.Runtime.InteropServices;
using Xunit;

namespace Launcher.Tests;

public class LauncherFr28ButlerIconTests
{
    static string RepoRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void Fr28_csproj_embeds_butler_application_icon()
    {
        string csproj = File.ReadAllText(Path.Combine(RepoRoot, "launcher", "JeevesAgent.csproj"));
        Assert.Contains("<ApplicationIcon>jeeves-butler.ico</ApplicationIcon>", csproj);
        string branding = File.ReadAllText(Path.Combine(RepoRoot, "launcher", "ConsoleBranding.cs"));
        Assert.Contains("IconBig", branding);
        Assert.Contains("ExtractIconEx", branding);
    }

    [Fact]
    public void Fr28_launcher_ico_matches_docs_mock()
    {
        byte[] launcher = File.ReadAllBytes(Path.Combine(RepoRoot, "launcher", "jeeves-butler.ico"));
        byte[] mock = File.ReadAllBytes(Path.Combine(RepoRoot, "docs", "mocks", "jeeves-butler.ico"));
        Assert.Equal(new byte[] { 0, 0, 1, 0 }, launcher.Take(4));
        Assert.Equal(mock, launcher);
    }

    [Fact]
    public void Fr28_built_exe_has_embedded_icon_resource()
    {
        string exe = Path.GetFullPath(Path.Combine(RepoRoot, "launcher", "bin", "Debug", "net8.0", "JeevesAgent.exe"));
        Assert.True(File.Exists(exe), "run dotnet build launcher/JeevesAgent.csproj before this test");
        int count = ExtractIconEx(exe, 0, null, null, 0);
        Assert.True(count >= 1, "FR #28: JeevesAgent.exe must embed jeeves-butler.ico");
    }

    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    static extern int ExtractIconEx(string lib, int index, nint[]? large, nint[]? small, int nIcons);
}