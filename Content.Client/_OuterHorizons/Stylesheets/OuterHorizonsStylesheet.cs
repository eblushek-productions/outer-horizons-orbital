using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Shared.Utility;

namespace Content.Client._OuterHorizons.Stylesheets;

/// <summary>
///     Стиль форка: всё берётся из NanotrasenStylesheet, кроме переопределённого здесь.
/// </summary>
public sealed class OuterHorizonsStylesheet : NanotrasenStylesheet
{
    public static readonly ResPath ThemeRoot = new("/Textures/_OuterHorizons/Interface/Theme");

    // Сначала ищем текстуру в папке форка, затем в официальной.
    public override Dictionary<Type, ResPath[]> Roots => new()
    {
        { typeof(TextureResource), [ThemeRoot, TextureRoot] },
    };

    public override ColorPalette PrimaryPalette => OuterHorizonsPalettes.Primary;
    public override ColorPalette SecondaryPalette => OuterHorizonsPalettes.Secondary;
    public override ColorPalette HighlightPalette => OuterHorizonsPalettes.Highlight;

    public OuterHorizonsStylesheet(object config, StylesheetManager man) : base(config, man)
    {
    }

    /// <summary>
    ///     Возвращает нашу текстуру, а пока она не нарисована - запасную.
    /// </summary>
    public static Texture TextureOrDefault(NanotrasenStylesheet sheet, string name, string fallback)
    {
        return sheet.TryGetTexture(new ResPath(name), out var texture)
            ? texture
            : sheet.GetTexture(new ResPath(fallback));
    }
}
