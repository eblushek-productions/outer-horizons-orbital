using Content.Client.Stylesheets.Palette;

namespace Content.Client._OuterHorizons.Stylesheets;

public static class OuterHorizonsPalettes
{
    // Цвета временные, замените на свои.
    public static readonly ColorPalette Primary = ColorPalette.FromHexBase("#2E303E", lightnessShift: 0.025f, chromaShift: 0f);
    public static readonly ColorPalette Secondary = ColorPalette.FromHexBase("#262830", lightnessShift: 0.025f, chromaShift: 0f);
    public static readonly ColorPalette Highlight = ColorPalette.FromHexBase("#5DB3C9");

    // Палитра отдельного стиля кнопки.
    public static readonly ColorPalette Terminal = ColorPalette.FromHexBase("#328499");

    public static readonly Color PressedText = Color.FromHex("#A0A0A0");

    // normal - обычный цвет кнопки. Чем меньше множитель, тем темнее.
    public static Color ButtonPressed(Color normal) => Darken(normal, 0.7f);
    public static Color PositivePressed(Color normal) => Darken(normal, 0.7f);
    public static Color NegativePressed(Color normal) => Darken(normal, 0.7f);
    public static Color TerminalPressed(Color normal) => Darken(normal, 0.7f);

    private static Color Darken(Color color, float factor)
    {
        return new Color(color.R * factor, color.G * factor, color.B * factor, color.A);
    }

    // Цвета светодиода индикатора
    public static readonly Color IndicatorOff = Color.FromHex("#606060");
    public static readonly Color IndicatorGreen = Color.FromHex("#3FD65A");
    public static readonly Color IndicatorYellow = Color.FromHex("#F2D43D");
    public static readonly Color IndicatorOrange = Color.FromHex("#ff850b");
}
