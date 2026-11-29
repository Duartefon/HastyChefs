using UnityEngine;


[CreateAssetMenu(fileName = "MovementSettings", menuName = "Scriptable Objects/SpringForceSettings")]
public class SpringForceSettings : ScriptableObject
{
    
    public Vector3 springStartPosition;
    [Range(0,15f)]
    public float RideSpringDamper = 4f;
    [Range(0,15f)]
    public float RideSpringStrength = 5f;

    public LayerMask _hitLayerMask;
    public float _rayMaxDistance;
    public float _rideHeight = 2f;

}
