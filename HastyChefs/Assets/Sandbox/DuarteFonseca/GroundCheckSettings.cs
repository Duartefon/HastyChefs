using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "GroundCheckSettings", menuName = "Scriptable Objects/CheckGroundSettings")]
public class CheckGroundSettings : ScriptableObject
{
    [Range(0.1f,10f)]
    public float Radius =  1.0f;
    [FormerlySerializedAs("HeightOffset")] [Range(0.1f,15f)]
    public float StandingHeightOffset = 3f;
    
    public float TumbleHeightOffset = 3f;
    
}
