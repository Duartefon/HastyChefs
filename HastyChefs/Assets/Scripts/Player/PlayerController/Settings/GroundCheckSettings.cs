using UnityEngine;
using UnityEngine.Serialization;

namespace HastyChefs.Player.PlayerController.Settings
{
    [CreateAssetMenu(fileName = "GroundCheckSettings", menuName = "Scriptable Objects/CheckGroundSettings")]
    public class CheckGroundSettings : ScriptableObject
    {
        [FormerlySerializedAs("Radius")] [Range(0.1f,10f)]
        public float radius =  1.0f;
        [FormerlySerializedAs("StandingHeight")] [FormerlySerializedAs("StandingHeightOffset")] [FormerlySerializedAs("HeightOffset")] [Range(0.1f,15f)]
        public float standingHeight = 3f;
    
        [FormerlySerializedAs("TumbleHeight")] public float tumbleHeight = 3f;
    
    }
}
