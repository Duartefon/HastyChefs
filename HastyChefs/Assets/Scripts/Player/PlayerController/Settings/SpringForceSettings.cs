using UnityEngine;

namespace HastyChefs.Player.PlayerController.Settings
{
    [CreateAssetMenu(fileName = "MovementSettings", menuName = "Scriptable Objects/SpringForceSettings")]
    public class SpringForceSettings : ScriptableObject
    {
    
        public Vector3 springStartPosition;
        [Range(0,50f)]
        public float RideSpringDamper = 4f;
        [Range(0,50f)]
        public float RideSpringStrength = 5f;

        public LayerMask HitLayerMask;
        public float RayMaxDistance;
        public float HeightOffset = 1.25f;

        public float ThresholdToIgnoreForce;
    
        public Vector3 GroundHeight()
        {
            return Vector3.down * HeightOffset; 
        }

    }
}
