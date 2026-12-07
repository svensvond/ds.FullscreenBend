// Update from inside the program: with "Nach Updates suchen" on, it looks for a newer release at start and once a day;
// a click on the version in the footer bar and "Updates prüfen" in the info dialog look at once (also with the switch
// off) and, if there is a newer version, ask at once whether to install it; the automatic check shows
// "Update <version>" in the footer bar and a toast, a click on it opens the dialog with the changes. "Jetzt
// aktualisieren" downloads and checks it, stops the area, exits and lets the updater replace the files and restart.
// After the restart a toast tells whether the update worked.
// Depends on: Updater, UpdateWindow, InfoWindows, AppSettings, Texts, MainWindow.xaml (UpdateButton, UpdateText).

using Wpf = System.Windows;
using WpfThreading = System.Windows.Threading;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private readonly WpfThreading.DispatcherTimer _updateTimer = new() { Interval = TimeSpan.FromHours(24) };

    private UpdateInfo? _update;

    private bool _updating;

    private void WireUpdates()
    {
        UpdateButton.Click += async (_, _) => await OfferUpdateAsync();
        _updateTimer.Tick += async (_, _) => await CheckForUpdateAsync();
        _updateTimer.Start();

        ReportLastUpdate();
        _ = CheckForUpdateLaterAsync();
    }

    private void ReportLastUpdate()
    {
        if (Updater.TakeLastResult() is not { } result)
            return;

        if (result == "ok")
        {
            Log.Write($"Update to {Updater.CurrentVersion} done.");
            ShowStatus(Texts.Get("UpdateDone", Updater.CurrentVersion), ToastKind.Done);
            return;
        }

        Log.Error($"Update failed: {result}");
        ShowStatus(Texts.Get("UpdateFailed", result), ToastKind.Warning);
    }

    private async Task CheckForUpdateLaterAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(5));
        await CheckForUpdateAsync();
    }

    // Click on the version in the footer bar: look at once; a newer version asks at once whether to install it.
    private async Task CheckFromVersionAsync()
    {
        VersionBadge.IsEnabled = false;
        var (update, _) = await CheckForUpdateAsync(true);
        VersionBadge.IsEnabled = true;

        if (update != null)
            await OfferUpdateAsync();
    }

    private void ShowInfo()
    {
        InfoWindows.ShowInfo(this, _version, _update, () => CheckForUpdateAsync(true), () => _ = OfferUpdateAsync());
    }

    private async Task<(UpdateInfo? Update, bool Failed)> CheckForUpdateAsync(bool manual = false)
    {
        if (!manual && !_settings.CheckUpdates || _updating)
            return (_update, false);

        try
        {
            var update = await Updater.FindNewerAsync();

            if (update == null)
            {
                if (manual)
                    ShowStatus(Updater.WithOnline(Texts.Get("UpdateNone", Updater.CurrentVersion)), ToastKind.Done);

                return (null, false);
            }

            if (!manual && !_settings.CheckUpdates)
                return (null, false);

            var isNew = _update?.Version != update.Version;
            _update = update;
            UpdateText.Text = Texts.Get("UpdateBadge", update.Version);
            UpdateButton.Visibility = Wpf.Visibility.Visible;

            if (isNew || manual)
                Log.Write($"Newer version found: {update.Tag}.");

            // A manual check asks at once instead of only hinting.
            if (isNew && !manual)
                ShowStatus(Texts.Get("UpdateAvailable", update.Version));

            return (update, false);
        }
        catch (Exception ex)
        {
            Log.Warning($"Looking for updates failed: {ex.Message}");

            if (manual)
                ShowStatus(Texts.Get("UpdateCheckFailed", ex.Message), ToastKind.Warning);

            return (null, true);
        }
    }

    private void ShowUpdateSetting()
    {
        if (_settings.CheckUpdates)
        {
            _ = CheckForUpdateAsync();
            return;
        }

        _update = null;
        UpdateButton.Visibility = Wpf.Visibility.Collapsed;
    }

    private async Task OfferUpdateAsync()
    {
        if (_update is not { } update || _updating || !UpdateWindow.Show(this, update, Updater.CurrentVersion.ToString()))
            return;

        _updating = true;
        UpdateButton.IsEnabled = false;
        ShowStatus(Texts.Get("UpdateLoading", update.Version));

        try
        {
            var files = await Updater.DownloadAsync(update);
            Updater.StartReplacing(files);
            Exit(false);
        }
        catch (Exception ex)
        {
            Log.Error($"Update {update.Tag} failed: {ex}");
            ShowStatus(Texts.Get("UpdateFailed", ex.Message), ToastKind.Warning);
            _updating = false;
            UpdateButton.IsEnabled = true;
        }
    }
}
