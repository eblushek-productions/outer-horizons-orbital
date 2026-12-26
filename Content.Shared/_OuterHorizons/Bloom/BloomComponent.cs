using Robust.Shared.GameStates;

namespace Content.Shared._OuterHorizons.Bloom;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BloomComponent : Component
{
    [DataField("vb"), AutoNetworkedField] public bool VB = false;
}
