using Content.Shared.Damage;
using Content.Shared.DeviceLinking;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._OuterHorizons.Drill;

/// <summary>
/// Damages everything in a rectangle in front of the entity and removes tiles there.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause]
public sealed partial class DrillComponent : Component
{
    /// <summary>
    /// Size of the work area across the drill, in tiles.
    /// </summary>
    [DataField]
    public int Width = 3;

    /// <summary>
    /// Size of the work area forward from the drill, in tiles.
    /// </summary>
    [DataField]
    public int Length = 1;

    /// <summary>
    /// Damage dealt to every entity in the area once per <see cref="Interval"/>.
    /// </summary>
    [DataField(required: true)]
    public DamageSpecifier Damage = default!;

    [DataField]
    public TimeSpan Interval = TimeSpan.FromSeconds(1);

    [DataField]
    public bool Enabled;

    /// <summary>
    /// Power consumption while the drill is working. Nothing is consumed otherwise.
    /// </summary>
    [DataField]
    public float ActiveLoad = 1000;

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextDrill;

    [DataField]
    public ProtoId<SinkPortPrototype> OnPort = "On";

    [DataField]
    public ProtoId<SinkPortPrototype> OffPort = "Off";

    [DataField]
    public ProtoId<SinkPortPrototype> TogglePort = "Toggle";
}
