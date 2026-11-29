using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public EnemyData _EnemyData;
    public float damageCooldown = 1f; 
    private float nextDamageTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        // 1. Önce Tag kontrolü (Performans için)
        if (collision.gameObject.CompareTag("Player"))
        {
            // 2. Cooldown kontrolü (Karakter anında erimesin diye)
            if (Time.time >= nextDamageTime)
            {
                PlayerHealth targetHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (targetHealth != null && _EnemyData != null)
                {
                    targetHealth.TakeDamage(_EnemyData.Damage);
                    nextDamageTime = Time.time + damageCooldown;
                }
            }
        }
    }
}