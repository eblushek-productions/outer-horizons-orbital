using Content.Server.GameTicking;
using Content.Shared._OuterHorizons.Intro;
using Content.Shared.GameTicking;
using Robust.Shared.Network;
using Robust.Shared.Player;

namespace Content.Server._OuterHorizons.Intro;

/// <summary>
/// Показывает игроку титры текущего пресета при первом спавне в раунде.
/// </summary>
public sealed partial class IntroTitlesSystem : EntitySystem
{
    [Dependency] private ServerGameTicker _ticker = default!;

    private readonly HashSet<NetUserId> _shown = new();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<PlayerSpawnCompleteEvent>(OnSpawnComplete);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(OnRoundRestart);
    }

    private void OnSpawnComplete(PlayerSpawnCompleteEvent ev)
    {
        ShowIntro(ev.Player);
    }

    private void OnRoundRestart(RoundRestartCleanupEvent ev)
    {
        _shown.Clear();
    }

    /// <summary>
    /// Можно вызывать из других систем, если они спавнят игрока в обход GameTicker.
    /// </summary>
    public void ShowIntro(ICommonSession session)
    {
        var preset = _ticker.CurrentPreset ?? _ticker.Preset;

        if (preset?.IntroText is not { } text)
            return;

        if (!_shown.Add(session.UserId))
            return;

        RaiseNetworkEvent(new IntroTitlesEvent(text, preset.IntroBackground?.ToString()), session);
    }
}
