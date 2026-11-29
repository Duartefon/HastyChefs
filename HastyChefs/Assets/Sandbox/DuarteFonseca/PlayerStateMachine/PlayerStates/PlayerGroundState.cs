using System;
using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public class PlayerGroundState : State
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
    
    
    
  
    
     
     public PlayerGroundState(PlayerContext playerContext, Action<PlayerStates> changeState, CapsuleCollider capsuleCollider, Transform crouchPivot, Transform cameraPivot, Stamina stamina, SpringForceSettings springUprightSettings )
     {

        ChangeState = changeState;

        Context =  playerContext;
        _rigidbody = playerContext.Rigidbody;
        _input = playerContext.Input;

        _capsuleCollider = capsuleCollider;
        _crouchPivot = crouchPivot;
        _cameraPivot = cameraPivot;

        _stamina = stamina;


        LevitationSpringForce = new SpringForce(
          transform: _rigidbody.transform, 
          rigidbody: _rigidbody, 
          hitLayerMask: Context.GroundLayer, 
          rayMaxDistance:6f
        );

        _springUprightSettings = springUprightSettings;





     }


     public override void Update()
     {
         
         Debug.Log("ESTOU A SER CHAMADO?");
        if(Context.IsDowned)
            ChangeState(PlayerStates.Downed);
        LevitationSpringForce.UpdateSpringForceSettings(settings: _springUprightSettings);
    
     }


     public override void PhysicsUpdate(){
 
         
         if (Context.IsDowned)
         {
            ChangeState(PlayerStates.Downed);
            return;
         
             
         }
         Context.HandleGroundCheck();
          
          
          
         
          
        HandleMove();
        if(Context.IsGrounded)
            HandleLevitation();
        HandleJump();
        HandleCrouch();
        HandleTumble();
        UpdateTumbleOrientation();

          var gravAccel = Context.IsGrounded ? 0.0f : Context.ControllerSettings.Gravity; 
      //  _rigidbody.AddForce(Vector3.down * gravAccel, ForceMode.Acceleration);
          
     }
     
     public void HandleJump()
     {
         var isGrounded = Context.IsGrounded;
         var _playerInput = _input;
         var _playerControllerSettings = Context.ControllerSettings;
         if (_playerInput.JumpPressed && isGrounded)
         {
             Vector3 vel = _rigidbody.linearVelocity;
             _rigidbody.linearVelocity = new Vector3(vel.x, 0f, vel.z);
             _rigidbody.AddForce(Vector3.up * _playerControllerSettings.JumpForce, ForceMode.Impulse);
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

             if (isGrounded)
                GroundMove(wishDir);
            
            else if(!Context.IsDowned)
                 ChangeState.Invoke(PlayerStates.Air);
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
            
            
            var cameraPosition = _cameraPivot.localPosition;
            _isCrouching = Context.Input.CrouchPressed;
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
        
            public void HandleTumble()
            {

                var input = Context.Input;
                if (Context.IsTumbled && Context.IsGrounded )
                {
                    if ( input.SprintHeld)
                    {
                        Context.IsTumbled = false;
                        
                        returnToWalking();
                    return;
                    }
                    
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
                    _rigidbody.AddForce((flatForward + Vector3.up * 0.25f) * Context.ControllerSettings.TumbleSpeed, ForceMode.Impulse);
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
  
        
/*
            
        private void RotateModel()
        { 
                
            cameraHolder.localRotation = Quaternion.identity;
            horizontalRotation += _playerInput.LookVector.x * _playerControllerSettings.SensX;
                        
            // 2. Smoothly align the human 3D model's Y-rotation to match look direction
            Quaternion targetBodyRotation = Quaternion.Euler(0f, horizontalRotation, 0f);
            playerModel.transform.rotation = Quaternion.Slerp(
                playerModel.transform.rotation,
                targetBodyRotation,
                _playerControllerSettings.ModelTurnSpeed * Time.deltaTime);
                
        }
        */
 
}
