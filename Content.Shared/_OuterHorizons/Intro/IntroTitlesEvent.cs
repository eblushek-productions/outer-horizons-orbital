using Robust.Shared.Serialization;

namespace Content.Shared._OuterHorizons.Intro;

/// <summary>
/// Сервер просит клиента показать начальные титры.
/// </summary>
[Serializable, NetSerializable]
public sealed class IntroTitlesEvent : EntityEventArgs
{
    /// <summary>Ключ локализации или обычный текст (можно с разметкой).</summary>
    public string Text;

    /// <summary>Путь к фоновому изображению, null - чёрный фон.</summary>
    public string? Background;

    public IntroTitlesEvent(string text, string? background)
    {
        Text = text;
        Background = background;
    }
}
