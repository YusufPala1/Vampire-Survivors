using UnityEngine;

[CreateAssetMenu(fileName = "HealthDropData", menuName = "Drops/HealthDropData")]
public class HealthDropData : ScriptableObject
{
    public string Name;//Prefab Name
    public float AddValue;//Health
}
