namespace JeevesAgent;

/// <summary>Launcher logs under %LOCALAPPDATA%\JeevesAgent (FR-B #3; jeeves-mcp#145 systemprofile guard).</summary>
public sealed class AgentLog : IDisposable
{
    public string LogDirectory { get; }
    public string LogFile { get; }
    private readonly StreamWriter _writer;
    private readonly object _gate = new();

    public AgentLog(string? localAppData = null)
    {
        string baseDir = AgentPaths.ResolveLocalAppData(localAppData);
        LogDirectory = Path.Combine(baseDir, "JeevesAgent", "logs");
        AgentPaths.EnsureWritableDirectory(LogDirectory);
        LogFile = Path.Combine(LogDirectory, $"launcher-{DateTime.Now:yyyyMMdd}.log");
        try
        {
            var stream = new FileStream(LogFile, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            _writer = new StreamWriter(stream) { AutoFlush = true };
        }
        catch (Exception ex)
        {
            throw new AgentLogInitializationException($"Cannot open launcher log '{LogFile}': {ex.Message}");
        }
    }

    public void Info(string message) => Write("INFO", message);

    public void Fatal(string message) => Write("FATAL", message);

    void Write(string level, string message)
    {
        string line = $"{DateTime.Now:O} {level} {message}";
        lock (_gate)
        {
            _writer.WriteLine(line);
        }
        if (level == "FATAL")
            Console.Error.WriteLine(line);
        else
            Console.WriteLine(line);
    }

    public void Dispose() => _writer.Dispose();
}
