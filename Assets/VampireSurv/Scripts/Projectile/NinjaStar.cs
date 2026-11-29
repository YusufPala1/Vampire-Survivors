using UnityEngine;

public class NinjaStar : MonoBehaviour
{
    public Transform player;
    [HideInInspector]public bool IsCollected = false;
    public float distance = 3f;
    public float orbitSpeed = 240f;
    public float selfSpinSpeed = 720f;
    private float currentAngle;
    public WeaponCardData NinjaStarCardData;
    public GameObject GameManager;
    LevelUp _levelUp;
    private void Awake()
    {
        _levelUp = GameManager.GetComponent<LevelUp>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        
    }
    private void LateUpdate() 
    {
        if (player == null) return;
        if (!IsCollected) return;

        TurnOrbitalandSelfAround();
            
    }
    private void TurnOrbitalandSelfAround()
    {
        // Yörünge pozisyonunu güncelle
        transform.position = GetOrbitalPosition();

        // Kendi ekseni etrafında dönüş
        transform.Rotate(0f, 0f, selfSpinSpeed * Time.deltaTime);
    }

    private Vector3 GetOrbitalPosition()
    {
        currentAngle += orbitSpeed * Time.deltaTime;
        float radians = currentAngle * Mathf.Deg2Rad;

        // Oyuncunun merkezine göre yarıçap ofsetini hesaplar
        Vector3 offset = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * distance;
        return player.position + offset;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null || NinjaStarCardData == null) return;
        if (!NinjaStarCardData.IsUnlocked) return;
        if (collision.CompareTag("Player") && !IsCollected)
        {
            if(NinjaStarCardData.currentEquipedCount < NinjaStarCardData.MaxEquipableCount)
            {
                IsCollected = true;
                currentAngle = NinjaStarCardData.currentEquipedCount * (360f / NinjaStarCardData.MaxEquipableCount);
                _levelUp.EquipedWeaponsDict[NinjaStarCardData.weaponType]++;
                NinjaStarCardData.currentEquipedCount++;    
            }
            return;
        }

        if (!IsCollected) return;
        Debug.Log("ÇARPIŞMA: " + collision.name);

        if (collision.CompareTag("Enemy") || collision.CompareTag("Chest"))
        {
            EnemyHealth targetHealth = collision.GetComponent<EnemyHealth>();
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(NinjaStarCardData.damage);
            }
        }
    }
}
