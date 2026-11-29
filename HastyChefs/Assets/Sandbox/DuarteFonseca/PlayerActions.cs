using Sandbox.DuarteFonseca;
using UnityEngine;
using UnityEngine.InputSystem;

public readonly struct PlayerActions
{
    // Read-only metadata source used strictly for compile-time GUIDs, to distinguish between owners
    private static PlayerInputActions _metadata;
    private static PlayerInputActions Metadata => _metadata ??= new PlayerInputActions();

   //Actions on the Generated PlayerInputActions C# class, from the PlayerActions InputMap
   //not sure if this should be private, but since they are readonly it's mostly fine
    public readonly InputAction Move;
    public readonly InputAction Look;
    public readonly InputAction Jump;
    public readonly InputAction Sprint;
    public readonly InputAction Interact;
    public readonly InputAction Crouch;
    public readonly InputAction Tumble;
    

    public PlayerActions(PlayerInput playerInput)
    {
        var asset = playerInput.actions;
        var map = Metadata.Player;

        Move     = asset.FindAction(map.Move.id);
        Look     = asset.FindAction(map.Look.id);
        Jump     = asset.FindAction(map.Jump.id);
        Sprint   = asset.FindAction(map.Sprint.id);
        Interact = asset.FindAction(map.Interact.id);
        Crouch = asset.FindAction(map.Crouch.id);
        Tumble = asset.FindAction(map.Tumble.id);
    }
    
    
    //Helpers
    public Vector2 MoveVector => Move.ReadValue<Vector2>();
    public Vector2 LookVector => Look.ReadValue<Vector2>();
    
    public bool JumpPressed => Jump.WasPressedThisFrame();
    
    public bool CrouchPressed => Crouch.WasPressedThisFrame();
    public bool SprintPressed => Sprint.WasPressedThisFrame();

    public bool SprintHeld => Sprint.IsPressed();
    
    public bool TumblePressed => Tumble.WasPressedThisFrame();

}