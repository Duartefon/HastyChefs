using UnityEngine;

[CreateAssetMenu(fileName = "EngineUpgrade", menuName = "Car/EngineUpgrade")]
public class EngineUpgrade : ScriptableObject
{
    public string displayName = "Normal Engine";
    [TextArea] public string description = "Standard engine.";

    public int cost = 0;

    [Range(1f, 2f)] public float maxSpeedMultiplier = 1f;
    [Range(1f, 2f)] public float powerMultiplier = 1f;
}
