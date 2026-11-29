using UnityEngine;

public class CollectBomber : MonoBehaviour
{
    public WeaponCardData BombThrowerCardData;
    private bool isCollected = false;
    public GameObject GameManager;
    LevelUp _levelUp;
    private void Awake()
    {
        _levelUp = GameManager.GetComponent<LevelUp>();
    }
    private void OnEnable()
    {
        isCollected = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Temas eden obje: " + collision.gameObject.name + " | Tag: " + collision.tag);

        if (BombThrowerCardData == null)
        {
            Debug.LogError("HATA: BombThrowerCardData ScriptableObject atanmamış!");
            return;
        }

        if (!BombThrowerCardData.IsUnlocked)
        {
            Debug.LogWarning("UYARI: Silah henüz Level-Up ile açılmamış (IsUnlocked = false)!");
            return;
        }

        // Ana objeyi de kapsayacak şekilde Player kontrolü
        if (collision.CompareTag("Player"))
        {
            if (!isCollected && BombThrowerCardData.IsUnlocked)
            {
                isCollected = true;

                
                if (BombThrowerCardData.currentEquipedCount < BombThrowerCardData.MaxEquipableCount)
                {
                    BombThrowerCardData.currentEquipedCount++;
                    _levelUp.EquipedWeaponsDict[BombThrowerCardData.weaponType]++;
                    Debug.Log("Bomba toplandı! Yeni adet: " + BombThrowerCardData.currentEquipedCount);
                }
                gameObject.GetComponent<SpriteRenderer>().sprite = null;
            }
        }
    }
}