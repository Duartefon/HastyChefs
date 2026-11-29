using UnityEngine;

[CreateAssetMenu(fileName = "WheelUpgrade", menuName = "Car/Wheel Upgrade")]
public class WheelUpgrade : ScriptableObject
{
    public string displayName = "Normal Wheels";
    [TextArea] public string description = "Standard wheels.";
    public int cost = 0;

    [Range(0.2f, 3f)] public float forwardGrip = 1f;
    [Range(0.2f, 3f)] public float sidewaysGrip = 1f;
}
