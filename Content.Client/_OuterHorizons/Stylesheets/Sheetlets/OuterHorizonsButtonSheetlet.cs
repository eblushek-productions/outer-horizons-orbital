using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.Sheetlets;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client._OuterHorizons.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class OuterHorizonsButtonSheetlet : Sheetlet<NanotrasenStylesheet>
{
    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {
        var rules = new List<StyleRule>();

        // Имя текстуры без расширения. Ещё нужна <имя>_pressed.png.
        AddStyle(rules, sheet, OuterHorizonsStyleClass.ButtonTerminal,
            "oh_button_terminal", OuterHorizonsPalettes.Terminal);

        return rules.ToArray();
    }

    private static void AddStyle(
        List<StyleRule> rules,
        NanotrasenStylesheet sheet,
        string styleClass,
        string textureName,
        ColorPalette palette)
    {
        // Пока нет своей текстуры состояния, берётся предыдущая по цепочке.
        var normal = OuterHorizonsStylesheet.TextureOrDefault(sheet, $"{textureName}.png", "button.svg.96dpi.png");
        var pressed = TextureOr(sheet, $"{textureName}_pressed.png", normal);

        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Class(styleClass)
            .Box(Box(normal)));

        ButtonSheetlet<NanotrasenStylesheet>.MakeButtonRules(rules, palette, styleClass);

        // Нажата мышью или включена через ToggleMode
        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Class(styleClass)
            .Pseudo(ContainerButton.StylePseudoClassPressed)
            .Box(Box(pressed)));
    }

    private static Texture TextureOr(NanotrasenStylesheet sheet, string name, Texture fallback)
    {
        return sheet.TryGetTexture(new ResPath(name), out var texture) ? texture : fallback;
    }

    private static StyleBoxTexture Box(Texture texture)
    {
        var box = new StyleBoxTexture { Texture = texture };
        box.SetPatchMargin(StyleBox.Margin.All, 10);
        box.SetPadding(StyleBox.Margin.All, 1);
        box.SetContentMarginOverride(StyleBox.Margin.Vertical, 2);
        box.SetContentMarginOverride(StyleBox.Margin.Horizontal, 14);
        return box;
    }
}
