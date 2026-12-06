namespace JeevesAgent;

/// <summary>One-line wait indicator. Frames, in order: | / - \</summary>
public static class WaitSpinner
{
    public static readonly char[] Frames = ['|', '/', '-', '\\'];

    public static char Frame(int index)
    {
        if (Frames.Length == 0) return '|';
        int i = index % Frames.Length;
        if (i < 0) i += Frames.Length;
        return Frames[i];
    }

    public static T Run<T>(string label, Func<T> work)
    {
        if (Console.IsOutputRedirected)
            return work();

        using var stop = new CancellationTokenSource();
        var thread = new Thread(() => Spin(label, stop.Token)) { IsBackground = true };
        thread.Start();
        try
        {
            return work();
        }
        finally
        {
            stop.Cancel();
            thread.Join(TimeSpan.FromSeconds(1));
            Console.Write("\r" + new string(' ', label.Length + 4) + "\r");
        }
    }

    static void Spin(string label, CancellationToken cancel)
    {
        int i = 0;
        while (!cancel.IsCancellationRequested)
        {
            try { Console.Write("\r" + label + " " + Frame(i)); } catch { return; }
            i++;
            if (cancel.WaitHandle.WaitOne(120)) return;
        }
    }
}
