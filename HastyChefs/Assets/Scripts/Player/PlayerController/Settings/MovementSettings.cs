using UnityEngine;
using UnityEngine.Serialization;
/// <summary>
/// Scriptable Object that defines the different settings for the controller movement. Usually to be used with PlayerControllerSettings class
/// </summary>
[CreateAssetMenu(fileName = "MovementSettings", menuName = "Scriptable Objects/MovementSettings")]
public class MovementSettings : ScriptableObject
{
    
    [Range(0.1f, 20)] public float moveSpeed = 5f;

    [Range(0.1f, 50 )] public float sprintSpeed = 8f;
    [Range(0.1f, 50)] public float jumpForce = 25f;
    [Range(0.1f, 50)] public float gravity = 20f;
    [Range(0.1f, 5)] public float groundCheckDistance = 0.2f;
            
            
    [Range(0.1f, 100)] public float acceleration = 50f;

    [Range(0.1f, 5)] public float tumbleVelocityThreshold = 4f;
    [Range(0.1f, 30)] public float tumbleSpeed = 20f;
    [Range(0.1f, 10)] public float tumbleTurnSpeed = 8f;
    [Header("Height Settings")]
    [Range(0.1f, 5f)] public float standingEyeHeight = 1.6f;
    [Range(0.1f, 2f)] public float crouchingEyeHeight = 0.9f;
    [Range(0.1f, 15f)] public float crouchTransitionSpeed = 10f;
    
    [Range(0.1f, 30f)] public float modelTurnSpeed = 5f;
    [Range(0.1f, 5f)] public float heightOffset = 1.25f;
    [Range(0.1f, 2f)] public float radius = 0.55f;
    
    [Header("Air Settings")]
    public float AirAcceleration = 80f;
    [Tooltip("Low speed cap along the wish direction (classic Quake/CS uses ~1.0 to 1.5)")]
    public float AirMaxWishSpeed = 1.2f;
    
    
}
