using UnityEngine;

public enum CardCategory
{
    DamageBoost,
    SpeedBoost,
    HealthBoost,
    InstanceHealth,
    CoolDownBoost,
    MagnetSpeedBoost,
    MagnetRangeBoost
}

[CreateAssetMenu(fileName = "CardData", menuName = "Data/StatCardData")]
public class BoostCardData : BaseCardData
{
    [Header("Stat Boost Values")]
    public CardCategory category;
    public float upgradeValue;
    public string rarity;
    public int intRarity;

    public override void ApplyEffect(LevelUp manager)
    {
        manager.ApplyUpgrade(this);
    }
}