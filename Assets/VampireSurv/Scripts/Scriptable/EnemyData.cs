using UnityEngine;
[CreateAssetMenu(fileName ="New Object",menuName ="Data/Enemy")]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Stats")]
    public string Name;
    public float Damage;
    public float Speed;
    public float Health;
    public Color color;

}
