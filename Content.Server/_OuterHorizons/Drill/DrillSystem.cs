using System.Numerics;
using Content.Server.Power.EntitySystems;
using Content.Shared.Damage.Systems;
using Content.Shared.DeviceLinking.Events;
using Content.Shared.Wall;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._OuterHorizons.Drill;

public sealed partial class DrillSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private DamageableSystem _damageable = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private PowerReceiverSystem _power = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DrillComponent, SignalReceivedEvent>(OnSignalReceived);
    }

    private void OnSignalReceived(Entity<DrillComponent> ent, ref SignalReceivedEvent args)
    {
        if (args.Port == ent.Comp.OnPort)
            ent.Comp.Enabled = true;
        else if (args.Port == ent.Comp.OffPort)
            ent.Comp.Enabled = false;
        else if (args.Port == ent.Comp.TogglePort)
            ent.Comp.Enabled = !ent.Comp.Enabled;
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<DrillComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var drill, out var xform))
        {
            if (!drill.Enabled || _timing.CurTime < drill.NextDrill)
                continue;

            if (!xform.Anchored || !_power.IsPowered(uid))
                continue;

            drill.NextDrill = _timing.CurTime + drill.Interval;
            Drill((uid, drill), xform);
        }
    }

    private void Drill(Entity<DrillComponent> ent, TransformComponent xform)
    {
        var points = GetAreaPoints(ent.Comp, xform);

        // A set, so that an entity covering several tiles is damaged only once.
        var targets = new HashSet<EntityUid>();
        foreach (var point in points)
        {
            var box = Box2.CenteredAround(point, new Vector2(0.8f, 0.8f));
            targets.UnionWith(_lookup.GetEntitiesIntersecting(xform.MapID, box, LookupFlags.Uncontained));
        }

        targets.Remove(ent.Owner);

        foreach (var target in targets)
        {
            _damageable.TryChangeDamage(target, ent.Comp.Damage, origin: ent.Owner);
        }

        foreach (var point in points)
        {
            TryDestroyTile(new MapCoordinates(point, xform.MapID));
        }
    }

    /// <summary>
    /// World positions of the tile centers in front of the drill.
    /// World space is used so the drill also works on other grids, e.g. asteroids.
    /// </summary>
    private List<Vector2> GetAreaPoints(DrillComponent drill, TransformComponent xform)
    {
        var (origin, rotation) = _transform.GetWorldPositionRotation(xform);
        var forward = rotation.ToWorldVec();
        var right = new Vector2(-forward.Y, forward.X);

        var points = new List<Vector2>();
        for (var distance = 1; distance <= drill.Length; distance++)
        {
            for (var i = 0; i < drill.Width; i++)
            {
                var offset = i - (drill.Width - 1) / 2;
                points.Add(origin + forward * distance + right * offset);
            }
        }

        return points;
    }

    private void TryDestroyTile(MapCoordinates coords)
    {
        if (!_map.TryFindGridAt(coords, out var gridUid, out var grid))
            return;

        var indices = _map.WorldToTile(gridUid, grid, coords.Position);

        foreach (var anchored in _map.GetAnchoredEntities(gridUid, grid, indices))
        {
            if (HasComp<WallComponent>(anchored))
                return;
        }

        _map.SetTile(gridUid, grid, indices, Tile.Empty);
    }
}
