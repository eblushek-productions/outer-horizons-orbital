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
}
