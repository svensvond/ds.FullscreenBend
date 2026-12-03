// Simple log with levels Verbose / Info / Warning / Error: console (when present) and
// %LOCALAPPDATA%\ds.FullscreenBend\log.txt ("time LEVEL message"); reports each entry (Written) and reads the last
// entries for the log tab. A log from before the levels is moved to log-alt.txt once at start; Clear empties it.

namespace ds.FullscreenBend;

internal enum LogLevel
{
    Verbose,
    Info,
    Warning,
    Error
}

internal readonly record struct LogEntry(LogLevel Level, string Line);

internal static class Log
{
    private static readonly object Sync = new();

    public static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ds.FullscreenBend", "log.txt");

    private const int LevelStart = 24;
    private const int LevelWidth = 7;

    public static event Action<LogEntry>? Written;

    public static void Verbose(string message) => Write(message, LogLevel.Verbose);

    public static void Warning(string message) => Write(message, LogLevel.Warning);

    public static void Error(string message) => Write(message, LogLevel.Error);

    public static void Write(string message, LogLevel level = LogLevel.Info)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {level.ToString().PadRight(LevelWidth)} {message}";

        lock (Sync)
        {
            Console.WriteLine(line);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.AppendAllText(FilePath, line + Environment.NewLine);
            }
            catch (IOException)
            {
            }
        }

        Written?.Invoke(new LogEntry(level, line));
    }

    public static void MoveOldFormat()
    {
        lock (Sync)
        {
            try
            {
                if (!File.Exists(FilePath))
                    return;

                var first = File.ReadLines(FilePath).FirstOrDefault();

                if (first == null || TryParseLevel(first, out _))
                    return;

                File.Move(FilePath, Path.Combine(Path.GetDirectoryName(FilePath)!, "log-alt.txt"), true);
            }
            catch (IOException)
            {
            }
        }
    }

    public static void Clear()
    {
        lock (Sync)
        {
            try
            {
                File.WriteAllText(FilePath, "");
            }
            catch (IOException)
            {
            }
        }
    }

    public static List<LogEntry> ReadTail(int count)
    {
        string[] lines;

        lock (Sync)
        {
            try
            {
                lines = File.Exists(FilePath) ? File.ReadAllLines(FilePath) : [];
            }
            catch (IOException)
            {
                lines = [];
            }
        }

        return (lines.Length <= count ? lines : lines[^count..])
            .Select(line => new LogEntry(TryParseLevel(line, out var level) ? level : LogLevel.Info, line))
            .ToList();
    }

    public static bool TryParseLevel(string line, out LogLevel level)
    {
        level = LogLevel.Info;

        return line.Length >= LevelStart + LevelWidth && Enum.TryParse(line.Substring(LevelStart, LevelWidth).Trim(), out level);
    }

    public static (string Time, string Message) Split(string line)
    {
        return line.Length >= LevelStart + LevelWidth + 1
            ? (line[..(LevelStart - 1)], line[(LevelStart + LevelWidth + 1)..])
            : ("", line);
    }
}
