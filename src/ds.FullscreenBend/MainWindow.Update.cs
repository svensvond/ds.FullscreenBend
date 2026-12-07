// Update from inside the program: with "Nach Updates suchen" on, it looks for a newer release at start and once a day,
// "Jetzt prüfen" looks at once (also with the switch off) and tells the result;
// a newer version shows "Update <version>" in the footer bar and a toast. A click opens the dialog with its changes;
// "Jetzt aktualisieren" downloads and checks it, stops the area, exits and lets the updater replace the files and
// restart. After the restart a toast tells whether the update worked.
// Depends on: Updater, UpdateWindow, AppSettings, Texts, MainWindow.xaml (UpdateButton, UpdateText).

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
        CheckNowButton.Click += async (_, _) => await CheckForUpdateAsync(true);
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
            ShowStatus(Texts.Get("UpdateDone", Updater.CurrentVersion));
            return;
        }

        Log.Error($"Update failed: {result}");
        ShowStatus(Texts.Get("UpdateFailed", result));
    }

    private async Task CheckForUpdateLaterAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(5));
        await CheckForUpdateAsync();
    }

    private async Task CheckForUpdateAsync(bool manual = false)
    {
        if (!manual && !_settings.CheckUpdates || _updating)
            return;

        CheckNowButton.IsEnabled = false;

        try
        {
            var update = await Updater.FindNewerAsync();

            if (update == null)
            {
                if (manual)
                    ShowStatus(Texts.Get("UpdateNone", Updater.CurrentVersion));

                return;
            }

            if (!manual && !_settings.CheckUpdates)
                return;

            var isNew = _update?.Version != update.Version;
            _update = update;
            UpdateText.Text = Texts.Get("UpdateBadge", update.Version);
            UpdateButton.Visibility = Wpf.Visibility.Visible;

            if (isNew || manual)
            {
                Log.Write($"Newer version found: {update.Tag}.");
                ShowStatus(Texts.Get("UpdateAvailable", update.Version));
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"Looking for updates failed: {ex.Message}");

            if (manual)
                ShowStatus(Texts.Get("UpdateCheckFailed", ex.Message));
        }
        finally
        {
            CheckNowButton.IsEnabled = true;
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
            ShowStatus(Texts.Get("UpdateFailed", ex.Message));
            _updating = false;
            UpdateButton.IsEnabled = true;
        }
    }
}
