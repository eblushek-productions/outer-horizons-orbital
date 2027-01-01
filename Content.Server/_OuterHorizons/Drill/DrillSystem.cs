using System.Linq;
using System.Numerics;
using Content.Server.Power.Components;
using Content.Server.Power.EntitySystems;
using Content.Shared._OuterHorizons.Drill;
using Content.Shared.Audio;
using Content.Shared.Damage.Systems;
using Content.Shared.DeviceLinking.Events;
using Content.Shared.Item;
using Content.Shared.Storage;
using Content.Shared.Storage.EntitySystems;
using Content.Shared.Wall;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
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
    [Dependency] private SharedAmbientSoundSystem _ambient = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedStorageSystem _storage = default!;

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
            if (!TryComp<ApcPowerReceiverComponent>(uid, out var receiver))
                continue;

            var working = drill.Enabled && xform.Anchored;
            var load = working ? drill.ActiveLoad : 0f;

            if (!MathHelper.CloseTo(receiver.Load, load))
            {
                _power.SetLoad(uid, load);
                // Give the power net time to update before the first cycle.
                drill.NextDrill = _timing.CurTime + drill.Interval;
                continue;
            }

            var active = working && _power.IsPowered(uid, receiver);
            _ambient.SetAmbience(uid, active);
            _appearance.SetData(uid, DrillVisuals.Active, active);

            if (!active || _timing.CurTime < drill.NextDrill)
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

        // Items are collected before damage is dealt, so stored items stay intact.
        CollectItems(ent.Owner, targets);

        foreach (var target in targets)
        {
            _damageable.TryChangeDamage(target, ent.Comp.Damage, origin: ent.Owner);
        }

        foreach (var point in points)
        {
            TryDestroyTile(new MapCoordinates(point, xform.MapID));
        }
    }

    private void CollectItems(EntityUid drill, HashSet<EntityUid> targets)
    {
        if (!TryComp<StorageComponent>(drill, out var storage))
            return;

        // ToList, because collected entities are removed from the set inside the loop.
        foreach (var target in targets.ToList())
        {
            if (!TryComp<ItemComponent>(target, out var item))
                continue;

            // Fails for anchored items and when there is no free space.
            if (!_storage.CanInsert(drill, target, out _, storage, item))
                continue;

            if (_storage.Insert(drill, target, out _, storageComp: storage, playSound: false))
                targets.Remove(target);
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
