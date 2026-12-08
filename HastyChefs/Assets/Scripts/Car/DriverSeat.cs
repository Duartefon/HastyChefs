using PurrNet;
using UnityEngine;
using UnityEngine.InputSystem;
using Ezereal;
using HastyChefs.Player.Interaction;
using HastyChefs.Player.PlayerController.PlayerStateMachine;
public class DriverSeat : NetworkBehaviour, IInteractable, IInteractionPoint
{
    [Header("References")]
    [SerializeField] EzerealCarController car;
    [SerializeField] Transform seatAnchor;
    [SerializeField] Transform exitPoint; // where the player lands when leaving
    [SerializeField] Transform doorPoint;
    [SerializeField] float enterRadius = 2f;

    [Header("Driving input (use dedicated actions)")]
    [SerializeField] InputActionReference accelerateAction;
    [SerializeField] InputActionReference brakeAction;
    [SerializeField] InputActionReference steerAction;    
    [SerializeField] InputActionReference handbrakeAction;
    [SerializeField] InputActionReference toggleEngineAction;
    [SerializeField] InputActionReference shiftUpAction;
    [SerializeField] InputActionReference shiftDownAction;
    [SerializeField] InputActionReference exitAction;

    PlayerStateMachine localDriver;
    float lastAccel, lastBrake, lastSteer, lastHandbrake;
    bool hadDriver; //server side
    bool IsOccupied => owner.HasValue;
    public string Prompt => "Drive";
    public Vector3 InteractionPosition => doorPoint.position;

    public bool CanInteract(PlayerInteractor who)
    {
        if (IsOccupied) return false;
        return Vector3.Distance(who.transform.position, doorPoint.position) <= enterRadius;
    }

    public void ServerInteract(PlayerInteractor who)
    {
        if (!who.owner.HasValue) return;
        GiveOwnership(who.owner.Value);
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();

        // Only the server simulates the van; clients just receive its transform.
        car.enabled = isServer;
        if (car.vehicleRB != null) car.vehicleRB.isKinematic = !isServer;

        Debug.Log($"Van spawned. isServer={isServer}, isOwner={isOwner}");
    }

    void Update()
    {
        if (isServer) WatchForDriverLeaving();

        if (isOwner && localDriver == null) BeginDriving();
        else if (!isOwner && localDriver != null) EndDriving();

        if (isOwner && localDriver != null) SendDriveInput();
    }

    void BeginDriving()
    {
        localDriver = FindLocalPlayer();
        if (localDriver == null) return;

        localDriver.EnterSeat(seatAnchor);
        SetDriveActions(true);

        // Force the first input to be sent (sentinel differs from any real value)
        lastAccel = lastBrake = lastSteer = lastHandbrake = -1f;
    }

    void EndDriving()
    {
        SetDriveActions(false);
        localDriver.ExitSeat(exitPoint.position);
        localDriver = null;
    }

    void SendDriveInput()
    {
        float accel = accelerateAction.action.ReadValue<float>();
        float brake = brakeAction.action.ReadValue<float>();
        float steer = steerAction.action.ReadValue<float>();
        float hand  = handbrakeAction.action.ReadValue<float>();

        // Only send when something changed
        if (!Mathf.Approximately(accel, lastAccel) || !Mathf.Approximately(brake, lastBrake) ||
            !Mathf.Approximately(steer, lastSteer) || !Mathf.Approximately(hand, lastHandbrake))
        {
            lastAccel = accel; lastBrake = brake; lastSteer = steer; lastHandbrake = hand;
            DriveInputServerRpc(accel, brake, steer, hand);
        }

        if (toggleEngineAction.action.WasPerformedThisFrame()) 
            ToggleEngineServerRpc();
        if (shiftUpAction.action.WasPerformedThisFrame())      
            ShiftServerRpc(true);
        if (shiftDownAction.action.WasPerformedThisFrame())    
            ShiftServerRpc(false);
        if (exitAction.action.WasPerformedThisFrame())         
            ExitServerRpc();
    }

    void SetDriveActions(bool enable)
    {
        var all = new[] { accelerateAction, brakeAction, steerAction, handbrakeAction,
                          toggleEngineAction, shiftUpAction, shiftDownAction, exitAction };
        foreach (var a in all)
        {
            if (enable) a.action.Enable();
            else a.action.Disable();
        }
    }

    static PlayerStateMachine FindLocalPlayer()
    {
        foreach (var p in FindObjectsByType<PlayerStateMachine>())
            if (p.isOwner) return p;
        return null;
    }

    [ServerRpc(requireOwnership: true)]
    void DriveInputServerRpc(float accel, float brake, float steer, float handbrake)
    {
        car.SetAcceleration(Mathf.Clamp01(accel));
        car.SetBrake(Mathf.Clamp01(brake));
        car.SetSteer(Mathf.Clamp(steer, -1f, 1f));
        car.SetHandbrake(Mathf.Clamp01(handbrake));
    }

    [ServerRpc(requireOwnership: true)]
    void ToggleEngineServerRpc() => car.ToggleEngine();

    [ServerRpc(requireOwnership: true)]
    void ShiftServerRpc(bool up)
    {
        if (up) car.ShiftUp();
        else car.ShiftDown();
    }

    [ServerRpc(requireOwnership: true)]
    void ExitServerRpc() => RemoveOwnership();

    // Covers exiting AND the owner disconnecting
    void WatchForDriverLeaving()
    {
        bool hasDriver = IsOccupied;
        if (hadDriver && !hasDriver) ParkVan();
        hadDriver = hasDriver;
    }

    void ParkVan()
    {
        car.SetAcceleration(0f);
        car.SetBrake(0f);
        car.SetSteer(0f);
        car.SetHandbrake(1f);
    }
}
