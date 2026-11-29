using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private bool IsCollected = false;
    [Header("Data")]
    public WeaponCardData LaserGunData;
    public GameManagement GameManager;
    LevelUp _levelUp;
    private void Awake()
    {
        _levelUp = GameManager.GetComponent<LevelUp>();
    }
    private void OnEnable()
    {
        IsCollected = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Temas eden obje: " + collision.gameObject.name + " | Tag: " + collision.tag);

        if (LaserGunData == null)
        {
            Debug.LogError("HATA: LaserGunData ScriptableObject atanmamış!");
            return;
        }

        if (!LaserGunData.IsUnlocked)
        {
            Debug.LogWarning("UYARI: Silah henüz Level-Up ile açılmamış (IsUnlocked = false)!");
            return;
        }

        // Ana objeyi de kapsayacak şekilde Player kontrolü
        if (collision.CompareTag("Player"))
        {
            if (!IsCollected && LaserGunData.IsUnlocked)
            {
                IsCollected = true;


                if (LaserGunData.currentEquipedCount < LaserGunData.MaxEquipableCount)
                {
                    LaserGunData.currentEquipedCount++;
                    _levelUp.EquipedWeaponsDict[LaserGunData.weaponType]++;
                    Debug.Log("Laser Gun toplandı! Yeni adet: " + LaserGunData.currentEquipedCount);
                }
                gameObject.GetComponent<SpriteRenderer>().sprite = null;
            }
        }
    }

}
