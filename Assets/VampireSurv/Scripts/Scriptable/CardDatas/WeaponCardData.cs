using UnityEngine;
public enum WeaponType
{
    Throwable,
    Active,
    Chargable
}
[CreateAssetMenu(fileName = "WeaponCardData", menuName = "Data/WeaponCardData")]
public class WeaponCardData : BaseCardData
{
    [Header("Weapon Status")]
    public WeaponType weaponType;
    public bool IsUnlocked;
    public bool IsAvailableToUnclock;
    public int currentEquipedCount;
    public int MaxEquipableCount = 6;
    public float damage;

    public override void ApplyEffect(LevelUp manager)
    {
        manager.EquipWeapon(this);
    }
}