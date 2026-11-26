using Content.Shared.Buckle;
using Content.Shared.Buckle.Components;
using Content.Shared.Movement.Systems;
using Content.Shared.Stunnable;
using Content.Shared.Standing;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations;
using Content.Shared.Movement.Events;

namespace Content.Shared._Funkystation.Traits.Assorted;

public sealed partial class WheelchairBoundSystem : EntitySystem
{
    [Dependency] private SharedBuckleSystem _buckleSystem = default!;
    [Dependency] private MovementSpeedModifierSystem _movementSpeedModifierSystem = default!;
    [Dependency] private StandingStateSystem _standingSystem = default!;
    [Dependency] private SharedStunSystem _stun = default!;
    [Dependency] private INetManager _net = null!;

    private readonly string _wheelchair = "VehicleWheelchair";

    public override void Initialize()
    {
        SubscribeLocalEvent<WheelchairBoundComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<WheelchairBoundComponent, BuckledEvent>(OnBuckled);
        SubscribeLocalEvent<WheelchairBoundComponent, UnbuckledEvent>(OnUnbuckled);
        SubscribeLocalEvent<WheelchairBoundComponent, RefreshMovementSpeedModifiersEvent>(OnSpeedRefresh);
        SubscribeLocalEvent<WheelchairBoundComponent, StandAttemptEvent>(OnTryStand);
    }

    private void OnStartup(EntityUid uid, WheelchairBoundComponent component, ComponentStartup args)
    {
        if (_net.IsServer)
        {
            var wheelchair = Spawn(_wheelchair, Transform(uid).Coordinates);
            _buckleSystem.TryBuckle(uid, uid, wheelchair);
        }

    }

    private void OnBuckled(EntityUid uid, WheelchairBoundComponent component, ref BuckledEvent args)
    {
        _standingSystem.Stand(uid);
        RemComp<KnockedDownComponent>(uid);
    }

    private void OnUnbuckled(EntityUid uid, WheelchairBoundComponent component, ref UnbuckledEvent args)
    {
        _standingSystem.Down(uid);
    }

    private void OnTryStand(EntityUid uid, WheelchairBoundComponent component, StandAttemptEvent args)
    {
        _stun.CancelKnockdownDoAfter(uid);
        args.Cancel();
    }

    private void OnSpeedRefresh(EntityUid uid, WheelchairBoundComponent component, RefreshMovementSpeedModifiersEvent args)
    {
        // If the player is down, adjust movement speed to let them crawl
        // Else if the player is standing, prevent movement
        if (_standingSystem.IsDown(uid))
        {
            args.ModifySpeed(component.CrawlSpeedModifier, component.CrawlSpeedModifier);
        }
        else
        {
            args.ModifySpeed(0, 0);
        }
    }
}
