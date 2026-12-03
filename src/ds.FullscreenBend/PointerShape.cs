// Converts a desktop duplication pointer shape (color, masked color, monochrome) into a BGRA image
// that can be drawn with alpha blending. Inverting pixels are approximated as opaque black.
// Depends on: Vortice.DXGI (OutduplPointerShapeInfo).

using Vortice.DXGI;

namespace ds.FullscreenBend;

internal static class PointerShape
{
    private const uint Monochrome = 1;
    private const uint Color = 2;
    private const uint MaskedColor = 4;

    public static byte[] ToBgra(byte[] buffer, OutduplPointerShapeInfo info, out int width, out int height)
    {
        width = (int)info.Width;
        height = info.Type == Monochrome ? (int)info.Height / 2 : (int)info.Height;
        var pitch = (int)info.Pitch;
        var result = new byte[width * height * 4];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var target = (y * width + x) * 4;

                switch (info.Type)
                {
                    case Color:
                        Array.Copy(buffer, y * pitch + x * 4, result, target, 4);
                        break;

                    case MaskedColor:
                        WriteMaskedColor(buffer, y * pitch + x * 4, result, target);
                        break;

                    case Monochrome:
                        WriteMonochrome(buffer, pitch, height, x, y, result, target);
                        break;
                }
            }
        }

        return result;
    }

    private static void WriteMaskedColor(byte[] buffer, int source, byte[] result, int target)
    {
        var xorPixel = buffer[source + 3] == 0xFF;
        var black = buffer[source] == 0 && buffer[source + 1] == 0 && buffer[source + 2] == 0;

        result[target] = buffer[source];
        result[target + 1] = buffer[source + 1];
        result[target + 2] = buffer[source + 2];
        result[target + 3] = xorPixel && black ? (byte)0 : (byte)0xFF;
    }

    private static void WriteMonochrome(byte[] buffer, int pitch, int height, int x, int y, byte[] result, int target)
    {
        var bit = (byte)(0x80 >> (x % 8));
        var andMask = (buffer[y * pitch + x / 8] & bit) != 0;
        var xorMask = (buffer[(y + height) * pitch + x / 8] & bit) != 0;

        byte value;
        byte alpha;

        if (andMask && !xorMask)
        {
            value = 0;
            alpha = 0;
        }
        else if (!andMask && xorMask)
        {
            value = 0xFF;
            alpha = 0xFF;
        }
        else
        {
            value = 0;
            alpha = 0xFF;
        }

        result[target] = value;
        result[target + 1] = value;
        result[target + 2] = value;
        result[target + 3] = alpha;
    }
}
