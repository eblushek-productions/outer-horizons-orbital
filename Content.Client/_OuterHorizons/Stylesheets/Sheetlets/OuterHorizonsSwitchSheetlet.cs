using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Stylesheets;
using Content.Client.UserInterface.Controls;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;
using static Content.Client.Stylesheets.StylesheetHelpers;
using System.Numerics;

namespace Content.Client._OuterHorizons.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class OuterHorizonsSwitchSheetlet : Sheetlet<NanotrasenStylesheet>
{
    private const float Scale = 2f;
    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {
        if (!sheet.TryGetTexture(new ResPath("oh_switch_off.png"), out var off) ||
            !sheet.TryGetTexture(new ResPath("oh_switch_on.png"), out var on))
            return [];

        var rules = new List<StyleRule>
        {
            // Выключен
            E<SwitchButton>()
                .ParentOf(Layer(SwitchButton.StyleClassTrackOutline))
                .Prop(TextureRect.StylePropertyTexture, off)
                .Prop(TextureRect.StylePropertyTextureSizeTarget, new Vector2(off.Width, off.Height) * Scale)
                .Modulate(Color.White),

            // Включён
            E<SwitchButton>()
                .PseudoPressed()
                .ParentOf(Layer(SwitchButton.StyleClassTrackOutline))
                .Prop(TextureRect.StylePropertyTexture, on)
                .Modulate(Color.White),

            // Недоступен: та же картинка, но темнее
            E<SwitchButton>()
                .PseudoDisabled()
                .ParentOf(Layer(SwitchButton.StyleClassTrackOutline))
                .Modulate(Color.FromHex("#808080")),
        };

        // Остальные слои делаем прозрачными
        string[] hidden =
        [
            SwitchButton.StyleClassTrackFill,
            SwitchButton.StyleClassThumbFill,
            SwitchButton.StyleClassThumbOutline,
            SwitchButton.StyleClassSymbol,
        ];

        foreach (var layer in hidden)
        {
            rules.Add(E<SwitchButton>()
                .ParentOf(Layer(layer))
                .Modulate(Color.Transparent));
        }

        return rules.ToArray();
    }

    // Класс повторён намеренно: так наши правила приоритетнее официальных.
    private static MutableSelectorElement Layer(string styleClass)
    {
        return E<TextureRect>()
            .Class(styleClass)
            .Class(styleClass)
            .Class(styleClass)
            .Class(styleClass);
    }
}
