using Content.Shared._OuterHorizons.Shuttles;
using Robust.Server.GameStates;

namespace Content.Server._OuterHorizons.Shuttles;

/// <summary>
/// Делает сущности с <see cref="ShuttleRadarTriangleComponent"/> видимыми всем клиентам,
/// чтобы их маркеры отображались на радаре вне обычного радиуса PVS.
/// </summary>
public sealed class ShuttleRadarTriangleSystem : EntitySystem
{
    [Dependency] private readonly PvsOverrideSystem _pvsOverride = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<ShuttleRadarTriangleComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<ShuttleRadarTriangleComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnStartup(Entity<ShuttleRadarTriangleComponent> ent, ref ComponentStartup args)
    {
        _pvsOverride.AddGlobalOverride(ent.Owner);
    }

    private void OnShutdown(Entity<ShuttleRadarTriangleComponent> ent, ref ComponentShutdown args)
    {
        if (TerminatingOrDeleted(ent))
            return;

        _pvsOverride.RemoveGlobalOverride(ent.Owner);
    }
}
