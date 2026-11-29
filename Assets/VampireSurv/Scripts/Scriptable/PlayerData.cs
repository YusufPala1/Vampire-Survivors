using UnityEngine;

[CreateAssetMenu(fileName = "New Object", menuName = "Data/PlayerData")]
public class PlayerData : ScriptableObject
{
    public float Damage;
    public float MaxHealth;
    public float Health;
    public float Speed;
    public Color _Color;
}
