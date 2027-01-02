using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._OuterHorizons.UserInterface.Controls;

public enum IndicatorState : byte
{
    Off,
    Green,
    Yellow,
    Orange,
}

public sealed class Indicator : Control
{
    public const string StyleClassFrame = "ohIndicatorFrame";
    public const string StyleClassLed = "ohIndicatorLed";

    private readonly TextureRect _led;
    private IndicatorState _state = IndicatorState.Off;

    public IndicatorState State
    {
        get => _state;
        set
        {
            if (_state == value)
                return;

            _led.RemoveStyleClass(GetStateClass(_state));
            _state = value;
            _led.AddStyleClass(GetStateClass(_state));
        }
    }

    public Indicator()
    {
        HorizontalAlignment = HAlignment.Center;
        VerticalAlignment = VAlignment.Center;

        _led = new TextureRect
        {
            StyleClasses = { StyleClassLed, GetStateClass(_state) },
        };

        // Светодиод рисуется поверх рамки
        AddChild(new TextureRect { StyleClasses = { StyleClassFrame } });
        AddChild(_led);
    }

    public static string GetStateClass(IndicatorState state)
    {
        return $"{StyleClassLed}{state}";
    }
}
