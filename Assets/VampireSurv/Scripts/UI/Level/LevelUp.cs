using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LevelUp : MonoBehaviour
{
    [Header("UI Panel")]
    public GameObject levelUpPanel;
    [Header("Equiped Slots")]
    public List<WeaponCardData> EquipedWeapons;
    public List<BaseCardData> EquipedBoosts;
    [System.NonSerialized] public Dictionary<CardCategory, int> EquipedBoostsDict = new();
    [System.NonSerialized] public Dictionary<WeaponType,int> EquipedWeaponsDict = new();

    [Header("Card Slots (4 Slot: 0,1,2 Stat - 3 Silah)")]
    public List<CardScript> cardSlots;

    [Header("Cards by its Class")]
    public List<BaseCardData> HealthCards;
    public List<BaseCardData> DamageCards;
    public List<BaseCardData> SpeedCards;
    public List<BaseCardData> MagnetCards;
    public List<BaseCardData> CoolDownCards;
    public List<BaseCardData> CollectibleHealthCards;
    public List<BaseCardData> WeaponCards;
    private List<List<BaseCardData>> StatLists = new();

    [Header("Base Values")]
    private float baseMoveSpeed = 6.5f;
    private float baseDamage = 15f;
    private float baseMaxHealth = 100f;
    private float baseMagnetSpeed = 7f;
    private float baseMagnetDistance = 3.25f *3.25f;
    [Header("Weapon Datas")]
    public WeaponCardData bombThrowerData;
    public WeaponCardData LaserGunData;
    public WeaponCardData NinjaStarData;

    [Header("Scripts")]
    public TextMeshProUGUI Level;
    public PlayerXP playerXP;
    public PlayerData playerData;
    public PlayerHealth playerHealth;
    public GameManagement GameManager;
    public MagnetRangeData magnetRangeData;
    public MagnetSpeedData magnetSpeedData;
    public PlayerStat playerStat;
    public BoostCardData coolDownData;
    public LaserGun laserGun;
    public BombThrower bombThrower;
    public Fire defaultGun;

    private void Awake()
    {
        GatherAllLists();
        levelUpPanel.SetActive(false);
        ResetStats();
    }

    private void OnEnable()
    {
        if (playerXP != null)
            playerXP.OnLevelUp += TriggerLevelUp;
    }

    private void OnDisable()
    {
        if (playerXP != null)
            playerXP.OnLevelUp -= TriggerLevelUp;
    }

    private void GatherAllLists()
    {
        StatLists.Clear();
        StatLists.Add(HealthCards);
        StatLists.Add(DamageCards);
        StatLists.Add(SpeedCards);
        StatLists.Add(CollectibleHealthCards);
        StatLists.Add(MagnetCards);
        StatLists.Add(CoolDownCards);
    }

    // İlk 3 slot için Stat havuzundan 3 farklı kart seçer
    private List<BaseCardData> GetThreeStatCards()
    {
        List<List<BaseCardData>> availableCategories = new(StatLists);
        List<BaseCardData> selected = new();

        int countToPick = Mathf.Min(3, availableCategories.Count);

        for (int i = 0; i < countToPick; i++)
        {
            int randomIndex = Random.Range(0, availableCategories.Count);
            List<BaseCardData> chosenCategory = availableCategories[randomIndex];

            if (chosenCategory != null && chosenCategory.Count > 0)
            {
                int randomCardIndex = Random.Range(0, chosenCategory.Count);
                selected.Add(chosenCategory[randomCardIndex]);
            }

            availableCategories.RemoveAt(randomIndex);
        }

        return selected;
    }

    // 4. slot için Silah havuzundan 1 kart seçer
    private BaseCardData GetWeaponCard()
    {
        if (WeaponCards == null || WeaponCards.Count == 0) return null;

        // 1. Henüz açılmamış (kilitli) silahları geçici bir listeye topla
        List<BaseCardData> availableWeapons = new();

        foreach (var card in WeaponCards)
        {
            if (card is WeaponCardData wData && !wData.IsUnlocked && wData.IsAvailableToUnclock)
            {
                availableWeapons.Add(card);
            }
        }

        // 2. Tüm silahlar zaten açılmışsa null dön (4. slot otomatik kapanır)
        if (availableWeapons.Count == 0) return null;

        // 3. Sadece açılmamış silahlar arasından rastgele birini seç
        return availableWeapons[Random.Range(0, availableWeapons.Count)];
    }

    public void ResetStats()
    {
        EquipedWeapons.Clear();
        EquipedBoosts.Clear();
        EquipedWeaponsDict.Clear();
        EquipedBoostsDict.Clear();
        if (playerData != null)
        {
            playerData.Damage = baseDamage;
            playerData.MaxHealth = baseMaxHealth;
            playerData.Speed = baseMoveSpeed;
            playerData.Health = baseMaxHealth;
            magnetRangeData.range = baseMagnetDistance;
            magnetSpeedData.MagnetSpeed = baseMagnetSpeed;
            magnetRangeData.collectedCount = 0;
        }

        // ScriptableObject hafızasını sıfırla
        foreach (var weaponCard in WeaponCards)
        {
            if (weaponCard is WeaponCardData wData)
            {
                wData.IsUnlocked = false;
                wData.currentEquipedCount = 0;
                wData.IsAvailableToUnclock = false;
            }
        }
    }

    public void TriggerLevelUp()
    {
        levelUpPanel.SetActive(true);
        Time.timeScale = 0f;
        CheckUnlockAvailability();
        // 1. İlk 3 Slot: Stat Kartları
        List<BaseCardData> statCards = GetThreeStatCards();
        for (int i = 0; i < 3; i++)
        {
            if (i < cardSlots.Count)
            {
                if (i < statCards.Count)
                {
                    cardSlots[i].gameObject.SetActive(true);
                    cardSlots[i].SetupCard(statCards[i], this);
                }
                else
                {
                    cardSlots[i].gameObject.SetActive(false);
                }
            }
        }

        // 2. 4. Slot (Index 3): Silah Kartı
        if (cardSlots.Count >= 4)
        {
            BaseCardData weaponCard = GetWeaponCard();
            if(weaponCard is WeaponCardData wData)
            {
                if (weaponCard != null && !wData.IsUnlocked)
                {
                    cardSlots[3].gameObject.SetActive(true);
                    cardSlots[3].SetupCard(weaponCard, this);
                }
                else
                {
                    cardSlots[3].gameObject.SetActive(false);
                }
            }
            else
            {
                cardSlots[3].gameObject.SetActive(false);
            }
            
        }

        if (Level != null && playerXP != null)
            Level.text = playerXP.currentLevel.ToString();
    }

    public void ApplyUpgrade(BoostCardData cardData)
    {
        if (cardData.category == CardCategory.DamageBoost)
            playerData.Damage += playerData.Damage * cardData.upgradeValue;
        else if (cardData.category == CardCategory.SpeedBoost)
            playerData.Speed += playerData.Speed * cardData.upgradeValue;
        else if (cardData.category == CardCategory.HealthBoost)
            playerData.MaxHealth += playerData.MaxHealth * cardData.upgradeValue;
        else if (cardData.category == CardCategory.InstanceHealth && playerHealth != null)
            playerHealth.Heal(cardData.upgradeValue);
        else if (cardData.category == CardCategory.MagnetSpeedBoost)
            magnetSpeedData.MagnetSpeed += cardData.upgradeValue;
        else if(cardData.category == CardCategory.MagnetRangeBoost && magnetRangeData.collectedCount < 6)
        {
            magnetRangeData.range += cardData.upgradeValue;
            magnetRangeData.collectedCount++;
        }
        else if(cardData.category == CardCategory.CoolDownBoost)
        {
            DecreaseCoolDown();
        }


        if (cardData.category != CardCategory.InstanceHealth)
        {
            if (EquipedBoostsDict.ContainsKey(cardData.category))
                EquipedBoostsDict[cardData.category]++;
            else
            {
                EquipedBoostsDict[cardData.category] = 1;
                EquipedBoosts.Add(cardData);
            }
        }

        ClosePanel();
    }
    private void DecreaseCoolDown()
    {
        laserGun.cooldown -= laserGun.cooldown * coolDownData.upgradeValue;
        bombThrower.Cooldown -= bombThrower.Cooldown * coolDownData.upgradeValue;
        defaultGun.fireRate -= defaultGun.fireRate * coolDownData.upgradeValue;
    }
    internal void EquipWeapon(WeaponCardData weaponCardData)
    {
        weaponCardData.IsUnlocked = true;
        if (weaponCardData.currentEquipedCount == 0)
        {
            weaponCardData.currentEquipedCount = 1;
            if(weaponCardData.title == "Bomb Thrower")
            {
                GameManager.GetComponent<WeaponDropSpawner>().BombThrowerList[0].SetActive(true);
                GameManager.GetComponent<WeaponDropSpawner>().BombThrowerList[0].GetComponent<SpriteRenderer>().sprite=null;
                EquipedWeaponsDict.Add(weaponCardData.weaponType, 1);
            }
            else if(weaponCardData.title == "Ninja Star")
            {
                GameManager.GetComponent<WeaponDropSpawner>().NinjaStarsList[0].SetActive(true);
                GameManager.GetComponent<WeaponDropSpawner>().NinjaStarsList[0].GetComponent<NinjaStar>().IsCollected = true;
                EquipedWeaponsDict.Add(weaponCardData.weaponType, 1);

            }
            else if (weaponCardData.title == "Laser Gun")
            {
                GameManager.GetComponent<WeaponDropSpawner>().LaserGunList[0].SetActive(true);
                GameManager.GetComponent<WeaponDropSpawner>().LaserGunList[0].GetComponent<SpriteRenderer>().sprite = null;
                EquipedWeaponsDict.Add(weaponCardData.weaponType, 1);

            }

            EquipedWeapons.Add(weaponCardData);
            
        }
        ClosePanel();
    }
    private void CheckUnlockAvailability()
    {
        if(playerXP.currentLevel >= 2) NinjaStarData.IsAvailableToUnclock = true;
        if(playerXP.currentLevel >= 4) bombThrowerData.IsAvailableToUnclock = true;
        if(playerXP.currentLevel >= 7) LaserGunData.IsAvailableToUnclock = true;
    }
    public void ClosePanel()
    {
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}