using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipedWeaponsUI : MonoBehaviour
{
    public GameObject GameManager;
    private LevelUp _levelUp;
    public List<EquipedCounter> WeaponSlots;
    private void Awake()
    {
        _levelUp = GameManager.GetComponent<LevelUp>();
    }
    private void OnEnable()
    {
        UpdateEquipedWeaponSlotsUI();
    }
    private void UpdateEquipedWeaponSlotsUI()
    {
        if (GameManager == null) return;
        foreach(var slot in WeaponSlots)
        {
            slot.gameObject.SetActive(false);
        }
        if (_levelUp.EquipedWeapons.Count > 0)
        {
            for(int i = 0; i < _levelUp.EquipedWeapons.Count; i++)
            {
                if (i < WeaponSlots.Count)
                {
                    WeaponCardData weapon = _levelUp.EquipedWeapons[i];
                    int currentLevel = 0;

                    if (_levelUp.EquipedWeaponsDict.ContainsKey(weapon.weaponType))
                        currentLevel = _levelUp.EquipedWeaponsDict[weapon.weaponType];

                    WeaponSlots[i].SetupTipBoxes(weapon.icon, currentLevel, weapon.MaxEquipableCount);
                }
            }
        }
        else return;
    }
}
