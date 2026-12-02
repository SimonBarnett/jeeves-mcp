namespace JeevesAgent;

/// <summary>Launcher logs under %LOCALAPPDATA%\JeevesAgent (FR-B #3).</summary>
public sealed class AgentLog : IDisposable
{
    public string LogDirectory { get; }
    public string LogFile { get; }
    private readonly StreamWriter _writer;
    private readonly object _gate = new();

    public AgentLog(string? localAppData = null)
    {
        string baseDir = localAppData
                         ?? Environment.GetEnvironmentVariable("LOCALAPPDATA")
                         ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                         ?? "";
        LogDirectory = Path.Combine(baseDir, "JeevesAgent", "logs");
        Directory.CreateDirectory(LogDirectory);
        LogFile = Path.Combine(LogDirectory, $"launcher-{DateTime.Now:yyyyMMdd}.log");
        var stream = new FileStream(LogFile, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
        _writer = new StreamWriter(stream) { AutoFlush = true };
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