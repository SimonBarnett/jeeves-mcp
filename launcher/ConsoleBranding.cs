using System.Runtime.InteropServices;

namespace JeevesAgent;

public static class ConsoleBranding
{
    public const string WindowTitle = "Jeeves Agent";
    public const string ButlerIconFile = "jeeves-butler.ico";

    const int IconSmall = 0;
    const int IconBig = 1;
    const int WmSeticon = 0x007f;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    static extern IntPtr GetConsoleWindow();

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern int ExtractIconEx(string file, int index, out IntPtr large, out IntPtr small, int nIcons);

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

    public static string? ResolveExePath()
    {
        string? path = Environment.ProcessPath;
        return !string.IsNullOrEmpty(path) && File.Exists(path) ? path : null;
    }

    public static bool TryApplyButlerIcon(string? exeDir)
    {
        if (!OperatingSystem.IsWindows()) return false;
        try
        {
            nint hwnd = GetConsoleWindow();
            if (hwnd == IntPtr.Zero)
                hwnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            if (hwnd == IntPtr.Zero) return false;

            nint large = IntPtr.Zero;
            nint small = IntPtr.Zero;
            string? exe = ResolveExePath();
            if (exe is not null)
                ExtractIconEx(exe, 0, out large, out small, 1);

            if (large == IntPtr.Zero || small == IntPtr.Zero)
            {
                string? icon = ResolveButlerIcon(exeDir);
                if (icon is null) return large != IntPtr.Zero || small != IntPtr.Zero;
                if (large == IntPtr.Zero)
                    large = LoadImage(IntPtr.Zero, icon, ImageIcon, 32, 32, LrLoadFromFile);
                if (small == IntPtr.Zero)
                    small = LoadImage(IntPtr.Zero, icon, ImageIcon, 16, 16, LrLoadFromFile);
            }

            if (large == IntPtr.Zero && small == IntPtr.Zero) return false;
            if (large != IntPtr.Zero)
                SendMessage(hwnd, WmSeticon, (IntPtr)IconBig, large);
            if (small != IntPtr.Zero)
                SendMessage(hwnd, WmSeticon, (IntPtr)IconSmall, small);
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