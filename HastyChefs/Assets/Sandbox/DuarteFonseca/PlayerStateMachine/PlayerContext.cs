using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public class PlayerContext : IEntityContext
{
    
     private Collider[] groundColliders;
     public LayerMask groundLayer;

     public LayerMask GroundLayer
     {
         get => groundLayer;
         set => groundLayer = value;
     }

     public bool IsFalling { get; set; }
     public bool IsAlive { get; set; }
     public bool IsGrounded { get; set; }
     public bool IsTumbled { get; set; }
     public IState CurrentState { get; set; }
    
     public PlayerActions Input { get; set; }
     public  PlayerControllerSettings ControllerSettings { get; set; }
     public SpringForceSettings SpringForceSettings { get; set; }
     public  CheckGroundSettings GroundCheckSettings{ get; set; }
     
     public Rigidbody Rigidbody { get; set; }
     public Camera Camera {get; set;}
     public Downed Downed { get; set; }
     public bool IsDowned => Downed.IsDowned;
     
     
     
     

    public PlayerContext(IState currentState, PlayerActions input, PlayerControllerSettings controllerSettings,
        Rigidbody rigidbody, Camera camera, LayerMask groundLayer)
    {
        CurrentState = currentState;
        Input =  input;
        ControllerSettings = controllerSettings;
        Rigidbody = rigidbody;
        Camera = camera;
        GroundLayer = groundLayer;
        
        IsGrounded = false;
        IsAlive = true;
        
        groundColliders = new Collider[5];

    }


    
    public void HandleGroundCheck()
    {
        var transform = Rigidbody.transform;
        Vector3 groundHeight = Vector3.down * GroundCheckSettings.StandingHeightOffset; 
        var radius =  GroundCheckSettings.Radius;
         
        Vector3 startPosition = transform.position + groundHeight; 
        var size = Physics.OverlapSphereNonAlloc(startPosition, radius: radius, groundColliders, GroundLayer);
       
        IsGrounded = size > 0;
    }


    public void DrawGizmos()
    {
        Vector3 startPosition = Rigidbody.transform.position + Vector3.down * GroundCheckSettings.StandingHeightOffset; ;
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawSphere(startPosition, radius: GroundCheckSettings.Radius);
    }

    
    
    
}
