using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class WeaponDropSpawner : MonoBehaviour
{
    public static WeaponDropSpawner Instance { get; private set; }

    [Header("Weapon Data")]
    public WeaponCardData ninjaStarCardData;

    [Header("Weapon Pool")]
    public List<GameObject> NinjaStarsList;//0
    public List<GameObject> BombThrowerList;//1
    public List<GameObject> LaserGunList;//2


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    public void SpawnWeaponDrop(WeaponCardData data,Vector3 SpawnPosition,int listNumber)
    {

        if (data == null || !data.IsUnlocked) return;
        if (data.currentEquipedCount >= data.MaxEquipableCount) return;
        GameObject drop = null;
        if (listNumber == 0)
        {
            drop = GetAvailableWeapon(NinjaStarsList);
        }
        else if(listNumber == 1)
        {
            drop = GetAvailableWeapon(BombThrowerList);
        }
        else if(listNumber == 2)
        {
            drop = GetAvailableWeapon(LaserGunList);
        }
        if(drop == null) return;

        drop.transform.position = SpawnPosition;
        drop.SetActive(true);
    }
    private GameObject GetAvailableWeapon(List<GameObject> list)
    {
        for(int i = 0; i < list.Count; i++)
        {
            if (!list[i].activeInHierarchy)
            {
                return list[i];
            }
        }
        return null;
    }
}
