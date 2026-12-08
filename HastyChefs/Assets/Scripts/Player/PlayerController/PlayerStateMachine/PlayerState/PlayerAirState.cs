using System;
using HastyChefs.Player.PlayerController.PlayerStateMachine;
using HastyChefs.Player.PlayerController.PlayerStateMachine.PlayerState;
using Player.PlayerController.PlayerStateMachine;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    private Collider[] _colliders;

    
    public PlayerAirState(PlayerContext playerContext,  Action<PlayerStates> changeState) : base(context: playerContext, changeState: changeState)
    {
        
        Debug.Log("AIR STATE CREATED");
        Context =  playerContext;
        
        ChangeState = changeState;
  
        
    }

    public override void PhysicsUpdate()
    {
       Context.HandleGroundCheck();
       if (Context.IsGrounded)
       {
           ChangeState.Invoke(PlayerStates.Ground);
           return;
       }
       Context.Rigidbody.AddForce(Vector3.down * Context.ControllerSettings.Gravity, ForceMode.Acceleration);


       AirAccelerate();

    }
    
    
    private void AirAccelerate()
    {
        var playerCamera = Context.Camera;
        
        Vector2 input = Context.Input.MoveVector;
        
        Vector3 camForward = Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up).normalized;
        Vector3 camRight = Vector3.ProjectOnPlane(playerCamera.transform.right, Vector3.up).normalized;
        Vector3 wishDir = Vector3.ClampMagnitude((camForward * input.y) + (camRight * input.x), 1f);

        
        
        var airMaxWishSpeed = Context.ControllerSettings.AirMaxWishSpeed;
        var airAcceleration = Context.ControllerSettings.AirAcceleration;
        var _rigidbody = Context.Rigidbody;
            
        if (wishDir.sqrMagnitude < 0.001f) return;

        Vector3 currentHorizontal = new Vector3(_rigidbody.linearVelocity.x, 0f, _rigidbody.linearVelocity.z);

        // 1. Project current velocity onto the desired movement direction
        float currentSpeedInWishDir = Vector3.Dot(currentHorizontal, wishDir);

        // 2. Only accelerate up to the low wish-speed cap (the secret to CS air-strafing)
        float addSpeed = airMaxWishSpeed - currentSpeedInWishDir;
        if (addSpeed <= 0f) return;

        // 3. Calculate acceleration step and clamp it so we don't overshoot the cap
        float accelSpeed = airAcceleration * Context.ControllerSettings.MoveSpeed * Time.fixedDeltaTime;
        if (accelSpeed > addSpeed)
            accelSpeed = addSpeed;

        _rigidbody.AddForce(wishDir * accelSpeed, ForceMode.VelocityChange);
    }

    public override void OnExit()
    {
        var rigidbody = Context.Rigidbody;
        var linearVelocity =  rigidbody.linearVelocity;
        rigidbody.linearVelocity = new Vector3(linearVelocity.x, 0f,  linearVelocity.z);
    }
}
