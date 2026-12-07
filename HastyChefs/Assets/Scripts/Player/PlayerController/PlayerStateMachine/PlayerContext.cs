using HastyChefs.Player.PlayerController.Settings;
using HastyChefs.Player.Vitals;
using Input;
using StateMachine;
using UnityEngine;

namespace Player.PlayerController.PlayerStateMachine
{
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

     
        //Model Settings
        public Transform CameraPivot { get; set; }
        private GameObject _playerModel;
        private float _horizontalRotation;
     
    
     
     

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

        public void SetPlayerModel(Transform cameraPivot, GameObject model)
        {
            CameraPivot = cameraPivot;
            _playerModel = model;
        }


        // it's useful that all states check if it's grounded
    
        public bool HandleGroundCheck()
        {
            var transform = Rigidbody.transform; 
            var offset = IsTumbled ? GroundCheckSettings.tumbleHeight : GroundCheckSettings.standingHeight;
        
            Debug.Log($"OFFSET: {offset}, isTumbled: {IsTumbled}");
        
            Vector3 height = Vector3.down * offset; 
            Vector3 startPosition = transform.position + height; 
         
        
        
            var radius =  GroundCheckSettings.radius;
            var size = Physics.OverlapSphereNonAlloc(startPosition, radius: radius, groundColliders, GroundLayer);
       
            return IsGrounded = size > 0;
        
        
        }
    
        // IN theory all states will want to check if it's grounded
        public void RotateModel()
        { 
                
            CameraPivot.localRotation = Quaternion.identity;
            _horizontalRotation += Input.LookVector.x * ControllerSettings.SensX;
                        
            // 2. Smoothly align the human 3D model's Y-rotation to match look direction
            Quaternion targetBodyRotation = Quaternion.Euler(0f, _horizontalRotation, 0f);
            _playerModel.transform.rotation = Quaternion.Slerp(
                _playerModel.transform.rotation,
                targetBodyRotation,
                ControllerSettings.ModelTurnSpeed * Time.deltaTime);
                
        }


        public void DrawGizmos()
        {
            var offset = IsTumbled ? GroundCheckSettings.tumbleHeight : GroundCheckSettings.standingHeight;
            var height = Vector3.down * offset;

            Vector3 startPosition = Rigidbody.transform.position + height;
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawSphere(startPosition, radius: GroundCheckSettings.radius);
        }

    
    
    
    
    
    }
}
