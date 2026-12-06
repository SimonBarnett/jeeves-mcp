using System.Runtime.InteropServices;

namespace JeevesAgent;

public static class ConsoleBranding
{
    public const string WindowTitle = "Jeeves Agent";
    public const string ButlerIconFile = "jeeves-butler.ico";

    const int IconSmall = 0;
    const int WmSeticon = 0x007f;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr LoadImage(IntPtr hInst, string name, uint type, int cx, int cy, uint fuLoad);

    const uint ImageIcon = 1;
    const uint LrLoadFromFile = 0x0010;

    public static string? ResolveButlerIcon(string? exeDir)
    {
        exeDir ??= Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
        string beside = Path.Combine(exeDir, ButlerIconFile);
        return File.Exists(beside) ? beside : null;
    }

    public static bool TryApplyButlerIcon(string? exeDir)
    {
        string? icon = ResolveButlerIcon(exeDir);
        if (icon is null) return false;
        if (!OperatingSystem.IsWindows()) return false;
        try
        {
            nint hwnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            if (hwnd == IntPtr.Zero) return false;
            nint hIcon = LoadImage(IntPtr.Zero, icon, ImageIcon, 16, 16, LrLoadFromFile);
            if (hIcon == IntPtr.Zero) return false;
            SendMessage(hwnd, WmSeticon, (IntPtr)IconSmall, hIcon);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void Apply(string? exeDir)
    {
        try { Console.Title = ConsoleOpening.Title(); } catch { /* headless */ }
        TryApplyButlerIcon(exeDir);
    }
}