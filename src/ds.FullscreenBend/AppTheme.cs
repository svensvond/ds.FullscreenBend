// Colour theme of all windows: accent colour and base colour (the tint of the translucent window), chosen in the settings.
// Puts the changing brushes into the application resources (used as DynamicResource) and draws the program icon in the
// accent colour (window, taskbar, notification area).
// Depends on: Theme.xaml (static brushes and styles).

using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Color = System.Windows.Media.Color;
using Application = System.Windows.Application;

namespace ds.FullscreenBend;

internal enum AccentColor { Orange, Gold, Blue, Teal, Violet, Pink, Green }

internal enum BaseColor { Graphite, Petrol, Navy, Black, Aubergine }

internal static class AppTheme
{
    public const byte GlassAlpha = 0xA8;

    private static readonly Dictionary<AccentColor, Color> Accents = new()
    {
        [AccentColor.Orange] = Color.FromRgb(0xF9, 0x73, 0x16),
        [AccentColor.Gold] = Color.FromRgb(0xF5, 0xA5, 0x24),
        [AccentColor.Blue] = Color.FromRgb(0x3B, 0x82, 0xF6),
        [AccentColor.Teal] = Color.FromRgb(0x14, 0xB8, 0xA6),
        [AccentColor.Violet] = Color.FromRgb(0xA7, 0x8B, 0xFA),
        [AccentColor.Pink] = Color.FromRgb(0xEC, 0x48, 0x99),
        [AccentColor.Green] = Color.FromRgb(0x22, 0xC5, 0x5E)
    };

    private static readonly Dictionary<BaseColor, Color> Bases = new()
    {
        [BaseColor.Graphite] = Color.FromRgb(38, 40, 44),
        [BaseColor.Petrol] = Color.FromRgb(14, 22, 28),
        [BaseColor.Navy] = Color.FromRgb(16, 21, 52),
        [BaseColor.Black] = Color.FromRgb(6, 6, 8),
        [BaseColor.Aubergine] = Color.FromRgb(30, 18, 40)
    };

    public static event Action? Changed;

    public static AccentColor CurrentAccent { get; private set; } = AccentColor.Orange;

    public static BaseColor CurrentBase { get; private set; } = BaseColor.Graphite;

    public static bool Translucent { get; set; }

    public static Color GetAccent(AccentColor accent) => Accents[accent];

    public static Color GetBase(BaseColor baseColor) => Bases[baseColor];

    public static Color Accent => Accents[CurrentAccent];

    public static void Apply(AccentColor accent, BaseColor baseColor)
    {
        CurrentAccent = accent;
        CurrentBase = baseColor;

        var resources = Application.Current.Resources;
        var a = Accents[accent];
        var b = Bases[baseColor];

        resources["Accent"] = Freeze(new SolidColorBrush(a));
        resources["AccentSoft"] = Freeze(new SolidColorBrush(WithAlpha(a, 0x29)));
        resources["AccentHover"] = Freeze(new SolidColorBrush(WithAlpha(a, 0x45)));
        resources["AccentFaint"] = Freeze(new SolidColorBrush(WithAlpha(a, 0x1A)));
        resources["AccentEdge"] = Freeze(new SolidColorBrush(WithAlpha(a, 0x5A)));
        resources["AccentLight"] = Freeze(new SolidColorBrush(Mix(a, Colors.White, 0.35)));
        resources["AccentColor"] = a;
        resources["Bg"] = Freeze(new SolidColorBrush(Translucent ? WithAlpha(b, GlassAlpha) : b));
        resources["BgSolid"] = Freeze(new SolidColorBrush(WithAlpha(b, 0xF2)));
        resources["BaseTile"] = Freeze(new SolidColorBrush(b));
        resources["LogoBrush"] = Freeze(new LinearGradientBrush(Mix(a, Colors.White, 0.2), Mix(a, Colors.Black, 0.3), 45));

        Changed?.Invoke();
    }


    // --- Program icon in the accent colour

    public static BitmapSource CreateIcon(int size)
    {
        var a = Accent;
        var visual = new DrawingVisual();

        using (var dc = visual.RenderOpen())
        {
            dc.PushTransform(new ScaleTransform(size / 64.0, size / 64.0));

            var accent = new SolidColorBrush(a);
            var white = System.Windows.Media.Brushes.White;
            dc.DrawRoundedRectangle(accent, null, new Rect(0, 0, 64, 64), 15, 15);
            dc.DrawRoundedRectangle(white, null, new Rect(9, 13, 46, 31), 4, 4);
            dc.DrawRoundedRectangle(accent, null, new Rect(13, 17, 21, 23), 2, 2);
            dc.DrawRoundedRectangle(new SolidColorBrush(Mix(a, Colors.White, 0.7)), null, new Rect(37, 17, 14, 23), 2, 2);
            dc.DrawRectangle(white, null, new Rect(28, 44, 8, 6));
            dc.DrawRoundedRectangle(white, null, new Rect(20, 49, 24, 4), 2, 2);
            dc.Pop();
        }

        var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }

    public static System.Drawing.Icon CreateTrayIcon(int size)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(CreateIcon(size)));

        using var stream = new MemoryStream();
        encoder.Save(stream);
        stream.Position = 0;

        using var bitmap = new System.Drawing.Bitmap(stream);
        var handle = bitmap.GetHicon();

        try
        {
            return (System.Drawing.Icon)System.Drawing.Icon.FromHandle(handle).Clone();
        }
        finally
        {
            Native.DestroyIcon(handle);
        }
    }


    // --- Colour helpers

    public static Color WithAlpha(Color color, byte alpha) => Color.FromArgb(alpha, color.R, color.G, color.B);

    public static Color Mix(Color color, Color other, double amount)
    {
        byte Blend(byte x, byte y) => (byte)Math.Round(x + (y - x) * amount);

        return Color.FromRgb(Blend(color.R, other.R), Blend(color.G, other.G), Blend(color.B, other.B));
    }

    private static T Freeze<T>(T freezable) where T : Freezable
    {
        freezable.Freeze();
        return freezable;
    }
}
