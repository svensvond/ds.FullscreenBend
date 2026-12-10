// Entry point. Normal start: main window (WPF) with notification area icon, applies command line options.
// Mirror, splitter and frame windows stay WinForms and run in the same message loop.
// Unexpected errors on the UI thread are logged as Error instead of ending the program.
// A second start passes its arguments to the running instance. "--setup ..." / "--uninstall" run elevated driver actions,
// "--device-tasks create <SID>" / "--device-tasks remove" the tasks of "Monitor komplett ausschalten".
// Depends on: AppSettings, BendController, MainWindow, DriverSetup, CommandOptions, InstanceChannel, FileAssociation, Texts,
// AppTheme, WindowBackdrop, PressFeedback, FocusMark.

namespace ds.FullscreenBend;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if ((args.Length is 3 or 4 && args[0] == "--setup") || (args.Length == 1 && args[0] == "--uninstall"))
            return DriverSetup.Run(args);

        if ((args.Length == 3 && args[0] == "--device-tasks" && args[1] == "create") || (args.Length == 2 && args[0] == "--device-tasks" && args[1] == "remove"))
            return DeviceSwitch.Run(args);

        using var instance = new Mutex(true, @"Local\ds.FullscreenBend", out var first);

        if (!first)
            return InstanceChannel.TrySend(args) ? 0 : 1;

        Log.MoveOldFormat();

        // Errors outside the WPF dispatcher (other threads, tasks, WinForms windows) end the program; at least the log says why.
        // The WinForms mode must be set before the first window exists.
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Error($"Program ends after an unexpected error: {e.ExceptionObject}");
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Log.Error($"Unexpected error in a background task: {e.Exception}");
            e.SetObserved();
        };
        System.Windows.Forms.Application.SetUnhandledExceptionMode(System.Windows.Forms.UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, e) => Log.Error($"Unexpected error in a window: {e.Exception}");

        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Integration.WindowsFormsHost.EnableWindowsFormsInterop();
        FileAssociation.Register();

        var settings = AppSettings.Load();
        Texts.Language = settings.Language;

        // After a crash the monitor setup of the last run is put back.
        DisplaySetup.Restore();

        using var controller = new BendController();
        using var channel = new InstanceChannel();

        var app = new System.Windows.Application { ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown };
        AppTheme.Translucent = WindowBackdrop.IsSupported;
        AppTheme.Apply(settings.Accent, settings.Base);
        PressFeedback.Register();
        FocusMark.Register();

        var window = new MainWindow(settings, controller, CommandOptions.Parse(args));

        app.DispatcherUnhandledException += (_, e) =>
        {
            Log.Error($"Unexpected error: {e.Exception}");
            window.ReportError(e.Exception.Message);
            e.Handled = true;
        };

        channel.Listen(message => window.Dispatcher.BeginInvoke(() => window.HandleCommand(CommandOptions.Parse(message))));

        window.Show();
        app.Run();
        return 0;
    }
}
