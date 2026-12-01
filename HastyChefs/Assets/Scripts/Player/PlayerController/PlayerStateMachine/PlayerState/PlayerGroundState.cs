using System;
using HastyChefs.Player.PlayerController.Settings;
using Input;
using Player.PlayerController.PlayerStateMachine;
using UnityEngine;


//TODO: an playerstate class will save a lot of headaches
namespace HastyChefs.Player.PlayerController.PlayerStateMachine.PlayerState
{
    public class PlayerGroundState : PlayerState
    {
     


        private Rigidbody _rigidbody;
        private PlayerActions  _input ;
     
     
        private SpringForce LevitationSpringForce { get; }
        private SpringForceSettings _springUprightSettings;
    
        private CapsuleCollider _capsuleCollider;

        private bool _isCrouching = false;
        private Transform _crouchPivot;
        private Transform _cameraPivot;

        private Stamina _stamina;

 
    
    
    
  
    
     
        public PlayerGroundState(PlayerContext playerContext, Action<PlayerStates> changeState,
            CapsuleCollider capsuleCollider, Transform crouchPivot, Transform cameraPivot, Stamina stamina,
            SpringForceSettings springUprightSettings ) : base( playerContext, changeState)
        {

            ChangeState = changeState;

            Context =  playerContext;
            _rigidbody = playerContext.Rigidbody;
            _input = playerContext.Input;

            _capsuleCollider = capsuleCollider;
            _crouchPivot = crouchPivot;
            _cameraPivot = cameraPivot;

            _stamina = stamina;

        
            var context = Context as PlayerContext;
        
            LevitationSpringForce = new SpringForce(
                transform: _rigidbody.transform, 
                rigidbody: _rigidbody,
                hitLayerMask: context!.GroundLayer,
                rayMaxDistance: 6f
            );

            _springUprightSettings = springUprightSettings;





        }


        public override void Update()
        {
         
       
    
        }


        public override void PhysicsUpdate(){
 
         
            if (Context.IsDowned)
            {
                ChangeState(PlayerStates.Downed);
                return;
         
             
            }
            //will change to air state if not grounded
            if (!Context.HandleGroundCheck())
            {
                ChangeState(PlayerStates.Air);
                return;
            }
          
          
          
         
          
            HandleMove();
            HandleJump();
            HandleLevitation();
            HandleCrouch();
            HandleTumble();
            UpdateTumbleOrientation();

          
        }

        public override void LateUpdate()
        {
            //guard clause is needed since RotateModel is being called on LateUpdate. If done in physicsUpdate, it's not needed 
            if (Context.IsTumbled) return;
            Context.RotateModel();

#if UNITY_EDITOR
            LevitationSpringForce.UpdateSpringForceSettings(settings: _springUprightSettings);
#endif
        }
     
        public void HandleJump()
        {
         
            if ( _input.JumpPressed)
            {
                Vector3 vel = _rigidbody.linearVelocity;
                _rigidbody.linearVelocity = new Vector3(vel.x, 0f, vel.z);
                _rigidbody.AddForce(Vector3.up * Context.ControllerSettings.JumpForce, ForceMode.Impulse);
            }
        }
     
        private void HandleMove()
        {
            var _playerInput =  Context.Input;
            var playerCamera = Context.Camera;
            var isGrounded = Context.IsGrounded;
            
            
            Vector2 input = _playerInput.MoveVector;

            Vector3 camForward = Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.ProjectOnPlane(playerCamera.transform.right, Vector3.up).normalized;
            Vector3 wishDir = Vector3.ClampMagnitude((camForward * input.y) + (camRight * input.x), 1f);

            GroundMove(wishDir);
            
           
        }
     
     

    
     
        private void HandleLevitation()
        {
            
            LevitationSpringForce.ApplySpringForce();
        }


        private void GroundMove(Vector3 wishDir)
        {
            var sprintSpeed = Context.ControllerSettings.SprintSpeed;
            var moveSpeed = Context.ControllerSettings.MoveSpeed;
            var isSprinting = _input.SprintHeld && _stamina.CanSprint;
            var speed =  isSprinting ? sprintSpeed : moveSpeed;
            _stamina.Tick(isSprinting, Time.deltaTime);
            var acceleration = Context.ControllerSettings.Acceleration;
            
            
            Vector3 currentHorizontal = new Vector3(_rigidbody.linearVelocity.x, 0f, _rigidbody.linearVelocity.z);
            Vector3 targetHorizontal = wishDir * speed;
            Vector3 velocityChange = Vector3.MoveTowards(currentHorizontal, targetHorizontal, acceleration * Time.fixedDeltaTime) - currentHorizontal;

            
            _rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);
        }
        public void HandleCrouch()
        {
            
            
            _isCrouching = Context.Input.CrouchHeld;
            
            if (_isCrouching)
            {
                   
                _capsuleCollider.height = 1.45f;
                _capsuleCollider.center = new Vector3(0, -0.5f, 0);
         
            }
            else
            {
                _capsuleCollider.height = 2;
                _capsuleCollider.center = new Vector3();
            }
                
            float targetY = _isCrouching ? Context.ControllerSettings.CrouchingEyeHeight : Context.ControllerSettings.StandingEyeHeight;
            Vector3 currentPos = _crouchPivot.localPosition;
            currentPos.y = Mathf.Lerp(currentPos.y, targetY, Context.ControllerSettings.CrouchTransitionSpeed * Time.deltaTime);
            _crouchPivot.localPosition = currentPos;
                
        }
       
        
        //improve the logic of this function
        public void HandleTumble()
        {

            var input = Context.Input;
            if (Context.IsTumbled  )
            {
                if ( input.SprintPressed)
                {
                    Context.IsTumbled = false;
                    //change how this work, rn can't apply physics after calling this, so the player groundcheck stays inside of the ground after getting up from a tumble
                    returnToWalking(); 
                        
                        
                }

                return;

            }

            if ( !Context.IsTumbled && input.SprintHeld && input.TumblePressed &&
                 _rigidbody.linearVelocity.magnitude > Context.ControllerSettings.TumbleVelocityThreshold)
            {
                Context.IsTumbled = true;

                // 1. Get flat forward & right directions from where Cinemachine is currently looking
                Vector3 flatForward = Vector3.ProjectOnPlane(Context.Camera.transform.forward, Vector3.up).normalized;
                if (flatForward.sqrMagnitude < 0.001f)
                    flatForward = Vector3.forward;

                Vector3 flatRight = Vector3.Cross(Vector3.up, flatForward).normalized;

                     
                // 3. Tilt 90° forward around flatRight without adding Y-axis twist
                Quaternion diveRotation = Quaternion.AngleAxis(90f, flatRight) * Quaternion.identity;
                _rigidbody.MoveRotation(diveRotation);
                    
                // 4. Launch forward along your look direction
                _rigidbody.AddForce((flatForward + Vector3.up * Context.ControllerSettings.TumbleJump) * Context.ControllerSettings.TumbleSpeed, ForceMode.Impulse);
            }
                
            
        }
            
        void returnToWalking()
        {
                
            // 1. Get flat forward & right directions from where Cinemachine is currently looking
            Vector3 flatForward = Vector3.ProjectOnPlane(Context.Camera.transform.forward, Vector3.up).normalized;
            if (flatForward.sqrMagnitude < 0.001f)
                flatForward = Vector3.forward;

            Vector3 flatRight = Vector3.Cross(Vector3.left, flatForward).normalized;

            Debug.Log("FlatRight: " + flatRight);
            // 3. Tilt 90° forward around flatRight without adding Y-axis twist
            Quaternion diveRotation = Quaternion.AngleAxis(-90f, flatRight) * Quaternion.identity; //it works, but I don't udernstand why the y axis is the right one
            _rigidbody.MoveRotation(diveRotation);
                
                
        }
            
        private void UpdateTumbleOrientation()
        {
            if (!Context.IsTumbled) return;

            Vector3 flatForward = GetFlatLookDirection();
            Quaternion targetRotation = GetProneRotation(flatForward);

            // Smoothly steer the lying-down capsule to point its head/feet toward where the player looks
            Quaternion smoothedRotation = Quaternion.Slerp(
                _rigidbody.rotation,
                targetRotation,
                Context.ControllerSettings.TumbleTurnSpeed * Time.fixedDeltaTime
            );

            _rigidbody.MoveRotation(smoothedRotation);
                
                
        }

        private Vector3 GetFlatLookDirection()
        {
            Vector3 flatForward = Vector3.ProjectOnPlane(Context.Camera.transform.forward, Vector3.up).normalized;
            return flatForward.sqrMagnitude < 0.001f ? Vector3.forward : flatForward;
        }

        private Quaternion GetProneRotation(Vector3 flatForward)
        {
            // Because the capsule is lying flat:
            // - Its local Up (+Y, top of head) points forward along flatForward
            // - Its local Forward (+Z, chest) points straight down into the floor (Vector3.down)
            return Quaternion.LookRotation(Vector3.down, flatForward);
        }
  
        
      

        
 
    }
}
