using UnityEngine;

public class DestroyableHealth : Health
{
    public Destructables _boxData;
    public GameObject GameManager;
    private ChestSpawner chestSpawner;
    public WeaponCardData NinjaStarCardData;
    public WeaponCardData BombThrowerCardData;
    public WeaponCardData LaserGunData;

    private void Awake()
    {
        chestSpawner = GameManager.GetComponent<ChestSpawner>();
    }
    private void OnEnable()
    {
        if (_boxData != null)
        {
            InitializeHealth(_boxData.MaxHealth);
        }
    }
    private void Start()
    {
        InitializeHealth(_boxData.MaxHealth);
    }
    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);   
    }
    protected override void OnDamage()
    {
        base.OnDamage();//EMPTY METHOD 
    }
    public override void Die()
    {
        base.Die();
        int ItemChance = Random.Range(0, 19);
        if (ItemChance < 5)
            HealthDropSpawner.Instance.SpawnHealthDrop(transform.position);
        else if (ItemChance >= 5 && ItemChance < 10)
        {
            if (NinjaStarCardData.currentEquipedCount >= NinjaStarCardData.MaxEquipableCount)
                HealthDropSpawner.Instance.SpawnHealthDrop(transform.position);
            else
                WeaponDropSpawner.Instance.SpawnWeaponDrop(NinjaStarCardData, transform.position, 0);
        }
        else if (ItemChance >= 10 && ItemChance < 15)
        {
            if (BombThrowerCardData.currentEquipedCount >= BombThrowerCardData.MaxEquipableCount)
                HealthDropSpawner.Instance.SpawnHealthDrop(transform.position);
            else
                WeaponDropSpawner.Instance.SpawnWeaponDrop(BombThrowerCardData, transform.position, 1);

        }
        else if(ItemChance >= 15 && ItemChance < 19)
        {
            if(LaserGunData.currentEquipedCount >= LaserGunData.MaxEquipableCount || !LaserGunData.IsUnlocked)
                HealthDropSpawner.Instance.SpawnHealthDrop(transform.position);
            else
                WeaponDropSpawner.Instance.SpawnWeaponDrop(LaserGunData, transform.position, 2);

        }

        gameObject.SetActive(false);
        chestSpawner.FreePosition(transform.position);
        

    }
}
