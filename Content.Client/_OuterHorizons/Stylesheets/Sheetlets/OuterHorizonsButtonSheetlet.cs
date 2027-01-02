using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.Sheetlets;
using Content.Client.Stylesheets.Stylesheets;
using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;
using static Content.Client.Stylesheets.StylesheetHelpers;
using Content.Client.Stylesheets.SheetletConfigs;

namespace Content.Client._OuterHorizons.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class OuterHorizonsButtonSheetlet : Sheetlet<NanotrasenStylesheet>
{
    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {
        var rules = new List<StyleRule>();

        // Обычная кнопка. Добавляется первой, чтобы свои стили ниже могли её перекрыть.
        AddBasePressed(rules, sheet);

        // Имя текстуры без расширения.
        AddStyle(rules, sheet, OuterHorizonsStyleClass.ButtonTerminal,
            "oh_button_terminal", OuterHorizonsPalettes.Terminal);

        AddPressedColors(rules, sheet);
        return rules.ToArray();
    }

    // Спрайт нажатия обычной кнопки. Пока button.svg.96dpi_pressed.png нет, ничего не меняется.
    private static void AddBasePressed(List<StyleRule> rules, NanotrasenStylesheet sheet)
    {
        // OpenLeft, OpenRight и OpenBoth выглядят как обычная кнопка
        string[] openClasses =
        [
            StyleClass.ButtonOpenLeft,
            StyleClass.ButtonOpenRight,
            StyleClass.ButtonOpenBoth,
        ];

        var normalBox = StyleBoxHelpers.BaseStyleBox(sheet);

        foreach (var openClass in openClasses)
        {
            // Класс кнопки повторён, чтобы перекрыть официальное правило
            rules.Add(E<ContainerButton>()
                .Class(ContainerButton.StyleClassButton)
                .Class(ContainerButton.StyleClassButton)
                .Class(openClass)
                .Box(normalBox));
        }

        if (!sheet.TryGetTexture(new ResPath("button.svg.96dpi_pressed.png"), out var pressed))
            return;

        var pressedBox = Box(pressed);

        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Pseudo(ContainerButton.StylePseudoClassPressed)
            .Box(pressedBox));

        foreach (var openClass in openClasses)
        {
            rules.Add(E<ContainerButton>()
                .Class(ContainerButton.StyleClassButton)
                .Class(ContainerButton.StyleClassButton)
                .Class(openClass)
                .Pseudo(ContainerButton.StylePseudoClassPressed)
                .Box(pressedBox));
        }

        // Квадратные кнопки: та же нарезка, что в официальном StyleBoxHelpers
        var square = Slice(StyleBoxHelpers.SquareStyleBox(sheet), pressed, 10, 3);
        AddPressed(rules, StyleClass.ButtonSquare, square);

        // Маленькие кнопки используют другую текстуру, оставляем её
        AddPressed(rules, StyleClass.ButtonSmall, StyleBoxHelpers.SmallStyleBox(sheet));
    }

    private static void AddPressed(List<StyleRule> rules, string styleClass, StyleBox box)
    {
        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Class(styleClass)
            .Pseudo(ContainerButton.StylePseudoClassPressed)
            .Box(box));
    }

    private static StyleBoxTexture Slice(StyleBoxTexture source, Texture texture, float left, float width)
    {
        return new StyleBoxTexture(source)
        {
            Texture = new AtlasTexture(texture,
                UIBox2.FromDimensions(new Vector2(left, 0), new Vector2(width, 24))),
        };
    }

    private static void AddStyle(
        List<StyleRule> rules,
        NanotrasenStylesheet sheet,
        string styleClass,
        string textureName,
        ColorPalette palette)
    {
        var normal = OuterHorizonsStylesheet.TextureOrDefault(sheet, $"{textureName}.png", "button.svg.96dpi.png");
        var box = Box(normal);

        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Class(styleClass)
            .Box(box));

        ButtonSheetlet<NanotrasenStylesheet>.MakeButtonRules(rules, palette, styleClass);

        AddPressed(rules, styleClass, box);
    }

    private static void AddPressedColors(List<StyleRule> rules, NanotrasenStylesheet sheet)
    {
        IButtonConfig cfg = sheet;

        AddPressedColor(rules, null,
            OuterHorizonsPalettes.ButtonPressed(cfg.ButtonPalette.Element));
        AddPressedColor(rules, StyleClass.Positive,
            OuterHorizonsPalettes.PositivePressed(cfg.PositiveButtonPalette.Element));
        AddPressedColor(rules, StyleClass.Negative,
            OuterHorizonsPalettes.NegativePressed(cfg.NegativeButtonPalette.Element));
        AddPressedColor(rules, OuterHorizonsStyleClass.ButtonTerminal,
            OuterHorizonsPalettes.TerminalPressed(OuterHorizonsPalettes.Terminal.Element));

        // Текст лежит прямо в кнопке
        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Pseudo(ContainerButton.StylePseudoClassPressed)
            .ParentOf(E<Label>())
            .FontColor(OuterHorizonsPalettes.PressedText));

        // Текст внутри контейнера (например, рядом с иконкой)
        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Pseudo(ContainerButton.StylePseudoClassPressed)
            .ParentOf(E())
            .ParentOf(E<Label>())
            .FontColor(OuterHorizonsPalettes.PressedText));
    }

    private static void AddPressedColor(List<StyleRule> rules, string? styleClass, Color color)
    {
        // Класс кнопки указан дважды намеренно: это повышает приоритет правила,
        // и оно перекрывает официальное независимо от порядка загрузки.
        rules.Add(E<ContainerButton>()
            .Class(ContainerButton.StyleClassButton)
            .Class(ContainerButton.StyleClassButton)
            .MaybeClass(styleClass)
            .Pseudo(ContainerButton.StylePseudoClassPressed)
            .Modulate(color));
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
