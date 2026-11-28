using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public class PlayerGroundState : IState
{
     
     private PlayerContext _context;

     private Rigidbody _rigidbody;
     private PlayerActions  _input ;
     private Collider[] groundColliders;
     
     
            private SpringForce _levitationSpringForce;
     
     public PlayerGroundState(PlayerContext playerContext)
     {
         
         Debug.Log("FUI CHAMADO PRIMEIRO");
          _context =  playerContext;
          _rigidbody = playerContext.Rigidbody;
          _input = playerContext.Input;

          groundColliders = new Collider[8];

          
          _levitationSpringForce = new SpringForce(
              transform: _rigidbody.transform, 
              rigidbody: _rigidbody, 
              hitLayerMask: _context.GroundLayer, 
              rayMaxDistance:6f
          );
     }

     public void PhysicsUpdate()
     {
        Debug.Log("FUI CHAMADO: ");
         
          HandleGroundCheck();
          HandleMove();
          if(_context.IsGrounded)
            HandleLevitation();
          HandleJump();
          
          var gravAccel = _context.IsGrounded ? 0.0f : _context.ControllerSettings.Gravity; 
        _rigidbody.AddForce(Vector3.down * gravAccel, ForceMode.Acceleration);
          
     }
     
     public void HandleJump()
     {
         var isGrounded = _context.IsGrounded;
         var _playerInput = _input;
         var _playerControllerSettings = _context.ControllerSettings;
         if (_playerInput.JumpVector >0 && isGrounded)
         {
             Vector3 vel = _rigidbody.linearVelocity;
             _rigidbody.linearVelocity = new Vector3(vel.x, 0f, vel.z);
             _rigidbody.AddForce(Vector3.up * _playerControllerSettings.JumpForce, ForceMode.Impulse);
         }
     }
     
     private void HandleMove()
        {
            var _playerInput =  _context.Input;
            var playerCamera = _context.Camera;
            var isGrounded = _context.IsGrounded;
            
            
            Vector2 input = _playerInput.MoveVector;

            Vector3 camForward = Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.ProjectOnPlane(playerCamera.transform.right, Vector3.up).normalized;
            Vector3 wishDir = Vector3.ClampMagnitude((camForward * input.y) + (camRight * input.x), 1f);

             if (isGrounded)
                GroundMove(wishDir);
   
            else //go to air state
                AirAccelerate(wishDir);
            
            
        }
        private void AirAccelerate(Vector3 wishDir)
        {
            var airMaxWishSpeed = _context.ControllerSettings.AirMaxWishSpeed;
            var airAcceleration = _context.ControllerSettings.AirAcceleration;
            
            if (wishDir.sqrMagnitude < 0.001f) return;

            Vector3 currentHorizontal = new Vector3(_rigidbody.linearVelocity.x, 0f, _rigidbody.linearVelocity.z);

            // 1. Project current velocity onto the desired movement direction
            float currentSpeedInWishDir = Vector3.Dot(currentHorizontal, wishDir);

            // 2. Only accelerate up to the low wish-speed cap (the secret to CS air-strafing)
            float addSpeed = airMaxWishSpeed - currentSpeedInWishDir;
            if (addSpeed <= 0f) return;

            // 3. Calculate acceleration step and clamp it so we don't overshoot the cap
            float accelSpeed = airAcceleration * _context.ControllerSettings.MoveSpeed * Time.fixedDeltaTime;
            if (accelSpeed > addSpeed)
                accelSpeed = addSpeed;

            _rigidbody.AddForce(wishDir * accelSpeed, ForceMode.VelocityChange);
        }
     
        private void HandleLevitation()
        {
            
            _levitationSpringForce.ApplySpringForce();
        }


        private void GroundMove(Vector3 wishDir)
        {
        
           
            var sprintSpeed = _context.ControllerSettings.SprintSpeed;
            var moveSpeed = _context.ControllerSettings.MoveSpeed; 
            var speed = _input.SprintVector > 0 ? sprintSpeed : moveSpeed;
            var acceleration = _context.ControllerSettings.Acceleration;
            
            Vector3 currentHorizontal = new Vector3(_rigidbody.linearVelocity.x, 0f, _rigidbody.linearVelocity.z);
            Vector3 targetHorizontal = wishDir * speed;
            Vector3 velocityChange = Vector3.MoveTowards(currentHorizontal, targetHorizontal, acceleration * Time.fixedDeltaTime) - currentHorizontal;

            
            _rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);
        }
        
        public void HandleGroundCheck()
        {
            var transform = _rigidbody.transform;
            Vector3 groundHeight = _context.ControllerSettings.GroundHeight();
            var radius =  _context.ControllerSettings.Radius;
            var groundLayer = _context.GroundLayer;
            Vector3 startPosition = transform.position + groundHeight; 
            var size = Physics.OverlapSphereNonAlloc(startPosition, radius: radius, groundColliders, groundLayer);

            _context.IsGrounded = size >= 1;

                
          
              
                
        }


 
}
