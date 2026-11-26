using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Generic;

namespace Content.Shared._Funkystation.Traits.Assorted;

/// <summary>
/// On adding spawns wheelchair prototype and tries buckle player to it, then self removing
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class WheelchairBoundComponent : Component
{
    /// <summary>
    /// Timer added to the total timer after triggering a WithdrawalStage increase.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public float CrawlSpeedModifier = 0.3f;
}
