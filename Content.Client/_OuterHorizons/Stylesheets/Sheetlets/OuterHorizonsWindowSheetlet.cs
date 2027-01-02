using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Stylesheets;
using Content.Client.UserInterface.Controls;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Client.UserInterface.CustomControls;
using Robust.Shared.Utility;
using static Content.Client.Stylesheets.StylesheetHelpers;
using System.Numerics;

namespace Content.Client._OuterHorizons.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class OuterHorizonsWindowSheetlet : Sheetlet<NanotrasenStylesheet>
{
    private const string HeaderClass = "WindowHeadingBackground";

    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {
        // Базовое FancyWindow
        var background = Box(sheet, "oh_window_background.png", "button.svg.96dpi.png", 8);
        background.SetContentMarginOverride(StyleBox.Margin.All, 24);
        background.TextureScale = new Vector2(4, 4);
        var header = Header(sheet, "oh_window_header.png");

        // Подложка: отступ 12, чтобы скошенные углы и винты не тянулись
        var panel = Box(sheet, "oh_panel_background.png", "button.svg.96dpi.png", 12);
        panel.SetContentMarginOverride(StyleBox.Margin.All, 24);
        panel.TextureScale = new Vector2(4, 4);

        // Стиль "Terminal"
        var terminal = Box(sheet, "oh_terminal_background.png", "button.svg.96dpi.png", 10);
        var terminalHeader = Header(sheet, "oh_terminal_header.png");

        return
        [
            // DefaultWindow: тот же фон и те же неподвижные углы
            E<PanelContainer>()
                .Class(DefaultWindow.StyleClassWindowPanel)
                .Panel(background)
                .Modulate(sheet.SecondaryPalette.Background),

            E<FancyWindow>()
                .ParentOf(E<PanelContainer>().Class(StyleClass.BackgroundPanel))
                .Panel(background)
                .Modulate(sheet.SecondaryPalette.Background),

            // Шапка лежит глубже: окно > BoxContainer > Control > PanelContainer
            E<FancyWindow>()
                .ParentOf(E<BoxContainer>())
                .ParentOf(E())
                .ParentOf(E<PanelContainer>().Class(HeaderClass))
                .Panel(header)
                .Modulate(sheet.PrimaryPalette.Element),

            E<FancyWindow>()
                .Class(OuterHorizonsStyleClass.WindowTerminal)
                .ParentOf(E<PanelContainer>().Class(StyleClass.BackgroundPanel))
                .Panel(terminal)
                .Modulate(OuterHorizonsPalettes.Terminal.BackgroundDark),

            E<PanelContainer>()
                .Class(OuterHorizonsStyleClass.WindowTerminalHeader)
                .Panel(terminalHeader)
                .Modulate(OuterHorizonsPalettes.Terminal.Element),

            // Подложка для содержимого окна
            E<PanelContainer>()
                .Class(OuterHorizonsStyleClass.Panel)
                .Panel(panel)
                .Modulate(sheet.SecondaryPalette.BackgroundLight),
        ];
    }

    // Пока нет своей текстуры, шапка - ровная заливка цветом из палитры.
    private static StyleBox Header(NanotrasenStylesheet sheet, string name)
    {
        if (!sheet.TryGetTexture(new ResPath(name), out var texture))
            return new StyleBoxFlat(Color.White);

        var box = new StyleBoxTexture { Texture = texture };
        box.SetPatchMargin(StyleBox.Margin.Bottom, 3);
        return box;
    }

    private static StyleBoxTexture Box(NanotrasenStylesheet sheet, string name, string fallback, float margin)
    {
        var box = new StyleBoxTexture
        {
            Texture = OuterHorizonsStylesheet.TextureOrDefault(sheet, name, fallback),
        };
        box.SetPatchMargin(StyleBox.Margin.All, margin);
        return box;
    }
}
