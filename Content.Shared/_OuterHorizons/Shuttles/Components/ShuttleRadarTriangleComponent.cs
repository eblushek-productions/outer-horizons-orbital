using Robust.Shared.GameStates;

namespace Content.Shared._OuterHorizons.Shuttles;

/// <summary>
/// Рисует сущность на радаре шаттла в виде треугольника.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ShuttleRadarTriangleComponent : Component
{
    [DataField, AutoNetworkedField]
    public Color Color = Color.Red;

    /// <summary>
    /// Размер треугольника в пикселях (от центра до вершины). Не зависит от зума радара.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float Size = 4f;

    /// <summary>
    /// Если true, вершина треугольника смотрит по направлению сущности.
    /// Если false, вершина всегда смотрит вверх по экрану.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool RotateWithEntity = true;

    [DataField, AutoNetworkedField]
    public bool Enabled = true;
}
