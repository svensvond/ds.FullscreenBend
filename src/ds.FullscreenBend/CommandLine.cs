// Command line: ds.FullscreenBend.exe ["<file>.fb"] [-window "<title*>"] [-size <percent>]
// A second start hands its arguments to the running instance through a named pipe (same user session).
// Depends on: BendConfig, Log.

using System.Diagnostics;
using System.IO.Pipes;
using System.Text;

namespace ds.FullscreenBend;

internal sealed class CommandOptions
{
    public string? ConfigPath { get; set; }

    public string? WindowTitle { get; set; }

    public int? Percent { get; set; }

    public bool IsEmpty => ConfigPath == null && WindowTitle == null && Percent == null;

    public static CommandOptions Parse(IReadOnlyList<string> args)
    {
        var options = new CommandOptions();

        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];

            if (IsSwitch(arg, "window") && i + 1 < args.Count)
                options.WindowTitle = args[++i];
            else if (IsSwitch(arg, "size") && i + 1 < args.Count && int.TryParse(args[++i].TrimEnd('%'), out var percent))
                options.Percent = Math.Clamp(percent, BendConfig.MinPercent, BendConfig.MaxPercent);
            else if (arg.EndsWith(BendConfig.FileExtension, StringComparison.OrdinalIgnoreCase))
                options.ConfigPath = Path.GetFullPath(arg);
            else
                Log.Warning($"Unknown command line argument: {arg}");
        }

        return options;
    }

    private static bool IsSwitch(string arg, string name)
    {
        return arg.TrimStart('-', '/').Equals(name, StringComparison.OrdinalIgnoreCase) && (arg.StartsWith('-') || arg.StartsWith('/'));
    }
}

internal sealed class InstanceChannel : IDisposable
{
    private static readonly string PipeName = $"ds.FullscreenBend.{Process.GetCurrentProcess().SessionId}";

    private readonly CancellationTokenSource _stop = new();

    public static bool TrySend(IReadOnlyList<string> args)
    {
        try
        {
            using var pipe = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
            pipe.Connect(3000);

            var absolute = args.Select(arg => arg.EndsWith(BendConfig.FileExtension, StringComparison.OrdinalIgnoreCase) ? Path.GetFullPath(arg) : arg);
            var message = Encoding.UTF8.GetBytes(string.Join('\n', absolute));
            pipe.Write(message, 0, message.Length);
            return true;
        }
        catch (Exception ex) when (ex is TimeoutException or IOException)
        {
            Log.Warning($"Running instance not reachable: {ex.Message}");
            return false;
        }
    }

    public void Listen(Action<string[]> onMessage)
    {
        Task.Run(async () =>
        {
            while (!_stop.IsCancellationRequested)
            {
                try
                {
                    using var server = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                    await server.WaitForConnectionAsync(_stop.Token);

                    using var reader = new StreamReader(server, Encoding.UTF8);
                    var text = await reader.ReadToEndAsync();
                    onMessage(text.Length == 0 ? [] : text.Split('\n'));
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    Log.Warning($"Instance channel error: {ex.Message}");
                    await Task.Delay(500);
                }
            }
        });
    }

    public void Dispose()
    {
        _stop.Cancel();
    }
}
