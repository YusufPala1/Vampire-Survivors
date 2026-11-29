using TMPro;
using UnityEngine;

public class PlayerStat : MonoBehaviour
{
    [Header("<color=green>TextMeshProUGUI</color>")]
    public TextMeshProUGUI PlayerLevel;
    public TextMeshProUGUI MaxHealth;
    public TextMeshProUGUI BombThrowerDamage;
    public TextMeshProUGUI NinjaStarDamage;
    public TextMeshProUGUI LaserGunThickness;
    public TextMeshProUGUI LaserGunDamage;
    public TextMeshProUGUI PistolDamage;
    public TextMeshProUGUI MagnetForce;
    public TextMeshProUGUI MagnetSpeed;
    public TextMeshProUGUI TotalKill;
    public TextMeshProUGUI PlayerSpeed;
    [Header("<color=blue>Datas</color>")]
    public LevelUp _levelUp;
    private PlayerXP _playerXP;
    public LaserGun laserGun;
    public WeaponCardData BTData;
    public WeaponCardData NSData;
    public WeaponCardData LGData;

    private void Awake()
    {
        _playerXP = _levelUp.playerXP;
    }
    private void OnEnable()
    {
        _playerXP.OnLevelUp += UpdatePlayerStats;
        UpdatePlayerStats();
    }
    private void OnDisable()
    {
        _playerXP.OnLevelUp -= UpdatePlayerStats;

    }
    public void UpdatePlayerStats()
    {
        PlayerLevel.text = "Player Level: " + "<color=red>" + _playerXP.currentLevel.ToString() + "</color>";
        MaxHealth.text = "Max Health: " + "<color=red>" + _levelUp.playerData.MaxHealth.ToString() + "</color>";
        MaxHealth.text = "Max Health: " + "<color=red>" + _levelUp.playerData.MaxHealth.ToString() + "</color>";
        if (BTData.IsUnlocked)
            BombThrowerDamage.text = "Bomb Thrower Damage: " + "<color=red>" + BTData.damage.ToString() + "</color>";
        else
            BombThrowerDamage.text = "Bomb Thrower Damage: <color=red>--Locked--</color>";
        if (NSData.IsUnlocked)
            NinjaStarDamage.text = "Ninja Star Damage: " + "<color=red>" + NSData.damage.ToString() + "</color>";
        else
            NinjaStarDamage.text = "Ninja Star Damage: <color=red>--Locked--</color>";
        if(LGData.IsUnlocked)
            LaserGunDamage.text = "Laser Gun Damage: "+"<color=red>" + LGData.damage.ToString() + "</color>";
        else
            LaserGunDamage.text = "Laser Gun Damage: <color=red>--Locked--</color>";
        if (LGData.IsUnlocked)
            LaserGunThickness.text = "Laser Gun Thickness: " + "<color=red>" + laserGun.LaserThickness.ToString() + "</color>";
        else
            LaserGunThickness.text = "Laser Gun Thickness: <color=red>--Locked--</color>";

        PistolDamage.text = "Pistol Damage(Default Weapon): "+ "<color=red>" + _levelUp.playerData.Damage.ToString() + "</color>";
        MagnetForce.text = "Magnet Range: " + "<color=red>" + _levelUp.magnetRangeData.range.ToString("F1") + "</color>";
        MagnetSpeed.text = "Magnet Speed: " + "<color=red>" + _levelUp.magnetSpeedData.MagnetSpeed.ToString() + "</color>";
        PlayerSpeed.text = "Player Speed: " + "<color=red>" + _levelUp.playerData.Speed.ToString() + "</color>";
        TotalKill.text = "Kill Count: " + "<color=red>"+_levelUp.GameManager.TotalKillCount.ToString()+"</color>";


    }
}
