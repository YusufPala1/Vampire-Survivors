using UnityEngine;

public class DroppedHealthScript : CollectibleDrops
{
    public bool isCollected { get; protected set; }
    public HealthDropData healthDropData;
    private void OnEnable()
    {
        isCollected = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;
        if (collision.CompareTag("Player"))
        {
            ApplyEffect(collision.gameObject);
            isCollected = true;
            DestroyCollectibleDrop();
        }
    }
    public override void ApplyEffect(GameObject target)
    {
        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        playerHealth.Heal(healthDropData.AddValue);
    }
    public override void DestroyCollectibleDrop()
    {
        if (isCollected)
        {
            base.DestroyCollectibleDrop();
        }
        else return;
    }
}
