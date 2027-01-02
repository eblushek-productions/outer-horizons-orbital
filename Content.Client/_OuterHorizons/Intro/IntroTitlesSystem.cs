using Content.Shared._OuterHorizons.Intro;
using Content.Shared.GameTicking;
using Robust.Client.GameObjects;
using Robust.Client.Input;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;

namespace Content.Client._OuterHorizons.Intro;

public sealed partial class IntroTitlesSystem : EntitySystem
{
    [Dependency] private IUserInterfaceManager _ui = default!;
    [Dependency] private IResourceCache _resources = default!;
    [Dependency] private IInputManager _input = default!;
    [Dependency] private InputSystem _inputSystem = default!;

    // Контекст без управления персонажем.
    private const string BlockedContext = "common";

    private IntroTitlesControl? _control;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeNetworkEvent<IntroTitlesEvent>(OnIntro);
        SubscribeNetworkEvent<RoundRestartCleanupEvent>(OnRoundRestart);
    }

    public override void Shutdown()
    {
        base.Shutdown();
        Close();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        if (_control == null)
            return;

        // Удаляем окно здесь, а не во время обхода интерфейса.
        if (_control.Finished)
        {
            Close();
            return;
        }

        // Пока идут титры, персонаж не должен реагировать на клавиши.
        if (_input.Contexts.ActiveContext != _input.Contexts.GetContext(BlockedContext))
            _input.Contexts.SetActiveContext(BlockedContext);
    }
    private void OnIntro(IntroTitlesEvent ev)
    {
        Close();

        TextureResource? background = null;
        if (ev.Background != null && !_resources.TryGetResource(ev.Background, out background))
            Log.Error($"Не найден фон титров: {ev.Background}");

        var text = Loc.TryGetString(ev.Text, out var localized) ? localized : ev.Text;

        _control = new IntroTitlesControl(text, background?.Texture);
        _ui.RootControl.AddChild(_control);
    }

    private void OnRoundRestart(RoundRestartCleanupEvent ev)
    {
        Close();
    }

    private void Close()
    {
        if (_control == null)
            return;

        _control.Orphan();
        _control = null;

        _inputSystem.SetEntityContextActive();
    }
}
