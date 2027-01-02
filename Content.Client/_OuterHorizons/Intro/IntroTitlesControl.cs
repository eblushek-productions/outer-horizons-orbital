using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Client._OuterHorizons.Intro;

/// <summary>
/// Полноэкранная сцена титров поверх всего интерфейса.
/// </summary>
public sealed class IntroTitlesControl : Control
{
    private const float FadeInTime = 7f;   // появление фона и текста
    private const float HoldTime = 3f;     // пауза до кнопки "начать игру"
    private const float FadeOutTime = 1.5f;
    private const float SkipAlpha = 0.4f;  // прозрачность кнопки пропуска

    public bool Finished { get; private set; }

    private readonly TextureRect _background;
    private readonly PanelContainer _textPanel;
    private readonly Button _button;

    private float _time;
    private float _closeTime;
    private bool _closing;
    private bool _ready;

    public IntroTitlesControl(string text, Texture? background)
    {
        // Не пропускаем клики в игру.
        MouseFilter = MouseFilterMode.Stop;
        RectClipContent = true;

        AddChild(new PanelContainer
        {
            PanelOverride = new StyleBoxFlat { BackgroundColor = Color.Black },
        });

        _background = new TextureRect
        {
            Texture = background,
            CanShrink = true,
            Stretch = TextureRect.StretchMode.KeepAspectCovered,
            Modulate = Color.White.WithAlpha(0f),
        };
        AddChild(_background);

        var label = new RichTextLabel { MaxWidth = 700 };
        label.SetMessage(FormattedMessage.FromMarkupPermissive(text));

        // Подложка, чтобы текст читался на любой картинке.
        _textPanel = new PanelContainer
        {
            PanelOverride = new StyleBoxFlat
            {
                BackgroundColor = Color.Black.WithAlpha(0.1f),
                ContentMarginLeftOverride = 24,
                ContentMarginRightOverride = 24,
                ContentMarginTopOverride = 16,
                ContentMarginBottomOverride = 16,
            },
            HorizontalAlignment = HAlignment.Center,
            VerticalAlignment = VAlignment.Center,
            Modulate = Color.White.WithAlpha(0f),
        };
        _textPanel.AddChild(label);

        var scroll = new ScrollContainer
        {
            VerticalExpand = true,
            HScrollEnabled = false,
        };
        scroll.AddChild(_textPanel);

        _button = new Button
        {
            Text = Loc.GetString("intro-titles-skip"),
            HorizontalAlignment = HAlignment.Center,
            MinSize = new Vector2(280, 40),
            Margin = new Thickness(0, 24, 0, 0),
            Modulate = Color.White.WithAlpha(SkipAlpha),
        };
        _button.OnPressed += _ => _closing = true;

        var layout = new BoxContainer
        {
            Orientation = BoxContainer.LayoutOrientation.Vertical,
            Margin = new Thickness(40),
        };
        layout.AddChild(scroll);
        layout.AddChild(_button);
        AddChild(layout);
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);

        // Ограничиваем шаг, чтобы лаг при загрузке не "съел" анимацию.
        var delta = MathF.Min(args.DeltaSeconds, 0.1f);
        _time += delta;

        var alpha = Math.Clamp(_time / FadeInTime, 0f, 1f);
        _background.Modulate = Color.White.WithAlpha(alpha);
        _textPanel.Modulate = Color.White.WithAlpha(alpha);

        if (!_ready && _time >= FadeInTime + HoldTime)
        {
            _ready = true;
            _button.Text = Loc.GetString("intro-titles-start");
            _button.Modulate = Color.White;
        }

        if (!_closing)
            return;

        // Modulate действует и на все дочерние элементы.
        _closeTime += delta;
        Modulate = Color.White.WithAlpha(Math.Clamp(1f - _closeTime / FadeOutTime, 0f, 1f));

        if (_closeTime >= FadeOutTime)
            Finished = true;
    }
}
