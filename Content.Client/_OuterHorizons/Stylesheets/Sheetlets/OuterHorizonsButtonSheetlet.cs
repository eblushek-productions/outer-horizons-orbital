using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.Sheetlets;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client._OuterHorizons.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class OuterHorizonsButtonSheetlet : Sheetlet<NanotrasenStylesheet>
{
    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {
        var rules = new List<StyleRule>();

        // Новый стиль кнопки - ещё один вызов AddStyle.
        AddStyle(rules, sheet, OuterHorizonsStyleClass.ButtonTerminal,
            "oh_button_terminal.png", OuterHorizonsPalettes.Terminal);

        return rules.ToArray();
    }

    private static void AddStyle(
        List<StyleRule> rules,
        NanotrasenStylesheet sheet,
        string styleClass,
        string textureName,
        ColorPalette palette)
    {
        var box = new StyleBoxTexture
        {
            Texture = OuterHorizonsStylesheet.TextureOrDefault(sheet, textureName, "button.svg.96dpi.png"),
        };
        box.SetPatchMargin(StyleBox.Margin.All, 10);
        box.SetPadding(StyleBox.Margin.All, 1);
        box.SetContentMarginOverride(StyleBox.Margin.Vertical, 2);
        box.SetContentMarginOverride(StyleBox.Margin.Horizontal, 14);

        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Class(styleClass)
            .Box(box));

        ButtonSheetlet<NanotrasenStylesheet>.MakeButtonRules(rules, palette, styleClass);
    }
}
