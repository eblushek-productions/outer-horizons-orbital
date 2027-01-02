using Content.Client._OuterHorizons.UserInterface.Controls;
using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;
using static Content.Client.Stylesheets.StylesheetHelpers;
using System.Numerics;

namespace Content.Client._OuterHorizons.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class OuterHorizonsIndicatorSheetlet : Sheetlet<NanotrasenStylesheet>
{
    private const float Scale = 2.5f;
    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {
        var rules = new List<StyleRule>
        {
            LedColor(IndicatorState.Off, OuterHorizonsPalettes.IndicatorOff),
            LedColor(IndicatorState.Green, OuterHorizonsPalettes.IndicatorGreen),
            LedColor(IndicatorState.Yellow, OuterHorizonsPalettes.IndicatorYellow),
            LedColor(IndicatorState.Orange, OuterHorizonsPalettes.IndicatorOrange),
        };

        if (sheet.TryGetTexture(new ResPath("oh_indicator_frame.png"), out var frame))
        {
            rules.Add(E<TextureRect>()
                .Class(Indicator.StyleClassFrame)
                .Prop(TextureRect.StylePropertyTexture, frame)
                .Prop(TextureRect.StylePropertyTextureSizeTarget,
                    new Vector2(frame.Width, frame.Height) * Scale));
        }

        if (sheet.TryGetTexture(new ResPath("oh_indicator_led.png"), out var led))
        {
            rules.Add(E<TextureRect>()
                .Class(Indicator.StyleClassLed)
                .Prop(TextureRect.StylePropertyTexture, led)
                .Prop(TextureRect.StylePropertyTextureSizeTarget,
                    new Vector2(led.Width, led.Height) * Scale));
        }

        return rules.ToArray();
    }

    private static StyleRule LedColor(IndicatorState state, Color color)
    {
        return E<TextureRect>()
            .Class(Indicator.GetStateClass(state))
            .Modulate(color);
    }
}
