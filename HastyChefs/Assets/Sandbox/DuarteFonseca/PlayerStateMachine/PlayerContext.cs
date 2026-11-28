using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public class PlayerContext : IEntityContext
{
    public PlayerContext(IState currentState, PlayerActions input, PlayerControllerSettings controllerSettings,
        Rigidbody rigidbody, Camera camera, LayerMask groundLayer)
    {
        CurrentState = currentState;
        Input =  input;
        ControllerSettings = controllerSettings;
        Rigidbody = rigidbody;
        Camera = camera;
        GroundLayer = groundLayer;
        
    }

    public LayerMask groundLayer;

    public LayerMask GroundLayer
    {
        get => groundLayer;
        set => groundLayer = value;
    }

    public bool IsFalling { get; set; }
    public bool IsAlive { get; set; }
    public bool IsGrounded { get; set; }
    public IState CurrentState { get; set; }
    
    public PlayerActions Input { get; set; }
    public  PlayerControllerSettings ControllerSettings { get; set; }
    public Rigidbody Rigidbody { get; set; }
    public Camera Camera {get; set;}
    
    
    
}
