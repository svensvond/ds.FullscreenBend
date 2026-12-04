// Look of the main window: tab pills with the sliding filled indicator and sliding content, state pill ("ACTIVE" with a
// running heartbeat line, "Stopped" with a grey dot), accent and base colour pickers (preview at once, kept with
// "Apply", undone with "Reset"), program icon in the accent colour (title bar, taskbar, notification area).
// Depends on: AppTheme, Texts, TrayIcon, Theme.xaml.

using System.Windows.Threading;
using Wpf = System.Windows;
using WpfAnimation = System.Windows.Media.Animation;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;

namespace ds.FullscreenBend;

internal partial class MainWindow
{
    private static readonly Wpf.Duration TabSlide = new(TimeSpan.FromMilliseconds(280));


    // --- Tabs

    private void WireTabs()
    {
        var buttons = new[] { UseTabButton, SettingsTabButton, LogTabButton };

        for (var index = 0; index < buttons.Length; index++)
        {
            var tab = index;
            buttons[index].Checked += (_, _) =>
            {
                Tabs.SelectedIndex = tab;
                MoveTabIndicator(true);
            };
        }

        TabBar.SizeChanged += (_, _) => MoveTabIndicator(false);

        Tabs.SelectionChanged += (_, e) =>
        {
            if (e.Source != Tabs)
                return;

            SlideInContent();

            if (!LogTab.IsSelected && LogSearch.IsKeyboardFocusWithin)
                ReleaseLogSearch();

            if (LogTab.IsSelected)
                Dispatcher.BeginInvoke(ScrollLogToEnd, DispatcherPriority.Loaded);
        };
    }

    private void MoveTabIndicator(bool animate)
    {
        var button = new[] { UseTabButton, SettingsTabButton, LogTabButton }.FirstOrDefault(b => b.IsChecked == true);

        if (button == null || button.ActualWidth <= 0)
            return;

        var left = button.TranslatePoint(new Wpf.Point(0, 0), TabBar).X;
        var width = button.ActualWidth;

        if (!animate)
        {
            TabIndicator.BeginAnimation(WpfControls.Canvas.LeftProperty, null);
            TabIndicator.BeginAnimation(Wpf.FrameworkElement.WidthProperty, null);
            WpfControls.Canvas.SetLeft(TabIndicator, left);
            TabIndicator.Width = width;
            return;
        }

        var ease = new WpfAnimation.CubicEase { EasingMode = WpfAnimation.EasingMode.EaseInOut };
        TabIndicator.BeginAnimation(WpfControls.Canvas.LeftProperty, new WpfAnimation.DoubleAnimation(left, TabSlide) { EasingFunction = ease });
        TabIndicator.BeginAnimation(Wpf.FrameworkElement.WidthProperty, new WpfAnimation.DoubleAnimation(width, TabSlide) { EasingFunction = ease });
    }

    private void SlideInContent()
    {
        if ((Tabs.SelectedItem as WpfControls.TabItem)?.Content is not Wpf.FrameworkElement content)
            return;

        var shift = new WpfMedia.TranslateTransform(18, 0);
        content.RenderTransform = shift;

        var ease = new WpfAnimation.CubicEase { EasingMode = WpfAnimation.EasingMode.EaseOut };
        var duration = new Wpf.Duration(TimeSpan.FromMilliseconds(240));

        shift.BeginAnimation(WpfMedia.TranslateTransform.XProperty, new WpfAnimation.DoubleAnimation(0, duration) { EasingFunction = ease });
        content.BeginAnimation(Wpf.UIElement.OpacityProperty, new WpfAnimation.DoubleAnimation(0, 1, duration));
    }


    // --- Log search field: narrow next to the level chips at rest; while focused or filled the chips step aside and the
    // field zooms open to the whole free width

    private const double LogSearchNarrow = 200;

    private void AnimateLogSearch(bool open, bool animate = true)
    {
        LogChips.Visibility = open ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
        LogChips.Measure(new Wpf.Size(double.PositiveInfinity, double.PositiveInfinity));

        var chips = open ? 0 : LogChips.DesiredSize.Width;
        var free = Math.Max(60, LogToolBar.ActualWidth - chips - LogActions.ActualWidth - LogSearchBox.Margin.Left);
        var target = open ? free : Math.Min(LogSearchNarrow, free);

        if (!animate)
        {
            LogSearchBox.BeginAnimation(Wpf.FrameworkElement.WidthProperty, null);
            LogSearchBox.Width = target;
            return;
        }

        var ease = new WpfAnimation.CubicEase { EasingMode = WpfAnimation.EasingMode.EaseOut };
        var duration = new Wpf.Duration(TimeSpan.FromMilliseconds(260));
        LogSearchBox.BeginAnimation(Wpf.FrameworkElement.WidthProperty, new WpfAnimation.DoubleAnimation(target, duration) { EasingFunction = ease });

        if (!open || LogSearchBox.RenderTransform is not WpfMedia.ScaleTransform scale)
            return;

        var pop = new WpfAnimation.DoubleAnimation(0.94, 1, duration) { EasingFunction = ease };
        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleXProperty, pop);
        scale.BeginAnimation(WpfMedia.ScaleTransform.ScaleYProperty, pop);
    }


    // --- State pill

    private void ShowStatePill(bool active, bool busy)
    {
        StatusPill.Background = (WpfMedia.Brush)FindResource(active ? "GreenSoft" : "Glass");
        StatusPill.BorderBrush = (WpfMedia.Brush)FindResource(active ? "GreenEdge" : "Edge");
        StatusPillText.Text = Texts.Get(active ? "PillActiveShort" : busy ? "PillBusy" : "PillStopped");
        StatusPillText.Foreground = (WpfMedia.Brush)FindResource(active ? "Accent2" : busy ? "Accent" : "Muted");
        StatusPillText.FontWeight = active ? Wpf.FontWeights.Bold : Wpf.FontWeights.Normal;
        StatusDot.Visibility = active ? Wpf.Visibility.Collapsed : Wpf.Visibility.Visible;
        HeartbeatBox.Visibility = active ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;

        var beat = active
            ? new WpfAnimation.DoubleAnimation(0, -26, TimeSpan.FromSeconds(1.6)) { RepeatBehavior = WpfAnimation.RepeatBehavior.Forever }
            : null;

        HeartbeatShift.BeginAnimation(WpfMedia.TranslateTransform.XProperty, beat);
    }


    // --- Colours and icon

    private void BuildColourPickers()
    {
        foreach (var accent in Enum.GetValues<AccentColor>())
        {
            var swatch = new WpfControls.RadioButton
            {
                Style = (Wpf.Style)FindResource("Swatch"),
                GroupName = "Accent",
                Tag = new WpfMedia.SolidColorBrush(AppTheme.GetAccent(accent)),
                DataContext = accent
            };

            swatch.Checked += (_, _) => OnColourPicked(accent, AppTheme.CurrentBase);
            AccentSwatches.Children.Add(swatch);
        }

        foreach (var baseColor in Enum.GetValues<BaseColor>())
        {
            var tile = new WpfControls.RadioButton
            {
                Style = (Wpf.Style)FindResource("Tile"),
                GroupName = "Base",
                Tag = new WpfMedia.SolidColorBrush(AppTheme.GetBase(baseColor)),
                DataContext = baseColor
            };

            tile.Checked += (_, _) => OnColourPicked(AppTheme.CurrentAccent, baseColor);
            BaseTiles.Children.Add(tile);
        }
    }

    private void ShowColours(AccentColor accent, BaseColor baseColor)
    {
        foreach (var swatch in AccentSwatches.Children.OfType<WpfControls.RadioButton>())
            swatch.IsChecked = (AccentColor)swatch.DataContext == accent;

        foreach (var tile in BaseTiles.Children.OfType<WpfControls.RadioButton>())
            tile.IsChecked = (BaseColor)tile.DataContext == baseColor;

        if (AppTheme.CurrentAccent != accent || AppTheme.CurrentBase != baseColor)
            AppTheme.Apply(accent, baseColor);

        UpdateColourNames();
    }

    private void OnColourPicked(AccentColor accent, BaseColor baseColor)
    {
        if (_showingConfig)
            return;

        AppTheme.Apply(accent, baseColor);
        UpdateColourNames();
        OnEdited();
    }

    private void UpdateColourNames()
    {
        AccentName.Text = Texts.Get($"Accent{AppTheme.CurrentAccent}");
        BaseName.Text = Texts.Get($"Base{AppTheme.CurrentBase}");

        foreach (var swatch in AccentSwatches.Children.OfType<WpfControls.RadioButton>())
            swatch.ToolTip = Texts.Get($"Accent{swatch.DataContext}");

        foreach (var tile in BaseTiles.Children.OfType<WpfControls.RadioButton>())
            tile.ToolTip = Texts.Get($"Base{tile.DataContext}");
    }

    private void OnThemeChanged()
    {
        LogoImage.Source = AppTheme.CreateIcon(60);
        Icon = AppTheme.CreateIcon(64);
        _tray.RefreshIcon();

        UpdateSizeText();
        UpdateConfigList();
    }
}
