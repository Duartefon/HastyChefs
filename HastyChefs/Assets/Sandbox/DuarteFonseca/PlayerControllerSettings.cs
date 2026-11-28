using UnityEngine;

public class PlayerControllerSettings
{
 

    [Header("Movement Settings")] //to move to a scriptable obj

    private float _moveSpeed = 5f;

    private float _sprintSpeed = 8f;
    private float _jumpForce = 25f;
    private float _gravity = 20f;
    private float _groundCheckDistance = 0.2f;
            
            
    private float _acceleration = 50f;

    private float _tumbleVelocityThreshold = 4f;
    private float _tumbleSpeed = 20f;
    [Header("Height Settings")]
    private float _standingEyeHeight = 1.6f;
    private float _crouchingEyeHeight = 0.9f;
    private float _crouchTransitionSpeed = 10f;
    
    private float _modelTurnSpeed = 5f;
    private float _heightOffset = 1.25f;
    private float radius = 0.55f;

    
    [Header("Air Movement (CS-Style)")]
    public float AirAcceleration = 80f;
    [Tooltip("Low speed cap along the wish direction (classic Quake/CS uses ~1.0 to 1.5)")]
    public float AirMaxWishSpeed = 1.2f;
    
    public float Radius
    {
        get => radius;
        set => radius = value;
    }
    


    public Vector3 GroundHeight()
    {   return Vector3.down * HeightOffset; 
    }

    public float HeightOffset
    {
        get => _heightOffset;
        set => _heightOffset = value;
    
    }


    // Properties Model Anim
     
     public float ModelTurnSpeed
     {
         get => _modelTurnSpeed;
         set => _modelTurnSpeed = value;
     }

     public float SensX
     {
         get => _sensX;
         set => _sensX = value;
     }

     private float _sensX = 5f;
    
    // Properties Movement
    public float MoveSpeed
    {
        get => _moveSpeed;
        set => _moveSpeed = value;
    }

    public float SprintSpeed
    {
        get => _sprintSpeed;
        set => _sprintSpeed = value;
    }

    public float JumpForce
    {
        get => _jumpForce;
        set => _jumpForce = value;
    }

    public float Gravity
    {
        get => _gravity;
        set => _gravity = value;
    }

    public float GroundCheckDistance
    {
        get => _groundCheckDistance;
        set => _groundCheckDistance = value;
    }

    public float Acceleration
    {
        get => _acceleration;
        set => _acceleration = value;
    }

    public float TumbleVelocityThreshold
    {
        get => _tumbleVelocityThreshold;
        set => _tumbleVelocityThreshold = value;
    }

    public float TumbleSpeed
    {
        get => _tumbleSpeed;
        set => _tumbleSpeed = value;
    }

    public float StandingEyeHeight
    {
        get => _standingEyeHeight;
        set => _standingEyeHeight = value;
    }

    public float CrouchingEyeHeight
    {
        get => _crouchingEyeHeight;
        set => _crouchingEyeHeight = value;
    }

    public float CrouchTransitionSpeed
    {
        get => _crouchTransitionSpeed;
        set => _crouchTransitionSpeed = value;
    }

}
