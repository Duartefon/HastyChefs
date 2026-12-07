using UnityEngine;

/// <summary>
/// Class that defines the settings for the player controller such as general movement, movement in the air, tumble, model and view settings
/// </summary>
public class PlayerControllerSettings
{
    [Header("Movement Settings")] private float _moveSpeed = 5f;

    private float _sprintSpeed = 8f;
    private float _jumpForce = 25f;
    private float _gravity = 20f;
    private float _groundCheckDistance = 0.2f;
    private float _acceleration = 50f;

    [Header("Tumble Settings")] private float _tumbleVelocityThreshold = 4f;
    private float _tumbleSpeed = 20f;
    private float _tumbleTurnSpeed = 8f;
    private float _tumbleJump = 1f;
    [Header("Height Settings")] private float _standingEyeHeight = 1.6f;
    private float _crouchingEyeHeight = 0.9f;
    private float _crouchTransitionSpeed = 10f;

    [Header("Model and View Settings")] private float _modelTurnSpeed = 5f;
    private float _heightOffset = 1.25f;
    private float _radius = 0.55f;


    [Header("Air Movement (CS-Style)")] private float _airAcceleration = 80f;

    [Tooltip("Low speed cap along the wish direction (classic Quake/CS uses ~1.0 to 1.5)")]
    private float _airMaxWishSpeed = 1.2f;


    /// <summary>
    /// Updates the player controller different settings specified in movementSettings
    /// </summary>
    /// <param name="movementSettings"></param>
    public void UpdatePlayercontrollerSettings(MovementSettings movementSettings)
    {
        //Movement 
        _moveSpeed = movementSettings.moveSpeed;
        _sprintSpeed = movementSettings.sprintSpeed;
        _jumpForce = movementSettings.jumpForce;
        _gravity = movementSettings.gravity;
        _acceleration = movementSettings.acceleration;

        // Air Movement Settings
        _airAcceleration = movementSettings.AirAcceleration;
        _airMaxWishSpeed = movementSettings.AirMaxWishSpeed;

        //SphereRaycast to check ground
        _groundCheckDistance = movementSettings.groundCheckDistance;
        _heightOffset = movementSettings.heightOffset;
        _radius = movementSettings.radius;

        //Tumble Settings
        _tumbleVelocityThreshold = movementSettings.tumbleVelocityThreshold;
        _tumbleTurnSpeed = movementSettings.tumbleTurnSpeed;
        _tumbleSpeed = movementSettings.tumbleSpeed;

        //Crouching Settings
        _standingEyeHeight = movementSettings.standingEyeHeight;
        _crouchingEyeHeight = movementSettings.crouchingEyeHeight;
        _crouchTransitionSpeed = movementSettings.crouchTransitionSpeed;

        //Model Settings
        _modelTurnSpeed = movementSettings.modelTurnSpeed;
    }

    //Generated properties
    public float AirAcceleration
    {
        get => _airAcceleration;
        set => _airAcceleration = value;
    }

    public float AirMaxWishSpeed
    {
        get => _airMaxWishSpeed;
        set => _airMaxWishSpeed = value;
    }

    public float Radius
    {
        get => _radius;
        set => _radius = value;
    }

    public Vector3 GroundHeight()
    {
        return Vector3.down * HeightOffset;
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

    public float TumbleTurnSpeed
    {
        get => _tumbleTurnSpeed;
        set => _tumbleTurnSpeed = value;
    }

    public float TumbleSpeed
    {
        get => _tumbleSpeed;
        set => _tumbleSpeed = value;
    }

    public float TumbleJump
    {
        get => _tumbleJump;
        set => _tumbleJump = value;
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