using System.Collections.Generic;
using UnityEngine;

public class HealthDropSpawner : MonoBehaviour
{
    public static HealthDropSpawner Instance {  get; private set; }
    public List<GameObject> SmallHealthDropsList;
    public List<GameObject> MediumHealhtDropList;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;

    }
    public void SpawnHealthDrop(Vector3 SpawnPosition)
    {
        GameObject Drop;
        int RandomChance = Random.Range(0, 100);
        if (RandomChance < 50)
            Drop = GetAvailableSmallHealthDrop();
        else
            Drop = GetAvailableMediumHealthDrop();
        if (Drop != null)
        {
            Drop.transform.position = SpawnPosition;
            Drop.SetActive(true);
        }
        else return;
        


    }

    private GameObject GetAvailableMediumHealthDrop()
    {
        if (MediumHealhtDropList.Count > 0)
        {
            for (int i = 0; i < MediumHealhtDropList.Count; i++)
            {
                if (!MediumHealhtDropList[i].activeInHierarchy)
                {
                    return MediumHealhtDropList[i];
                }
            }
            return null;
        }
        else
        {
            return null;
        }
    }

    private GameObject GetAvailableSmallHealthDrop()
    {
        if (SmallHealthDropsList.Count > 0)
        {
            for (int i = 0; i < SmallHealthDropsList.Count; i++)
            {
                if (!SmallHealthDropsList[i].activeInHierarchy)
                {
                    return SmallHealthDropsList[i];
                }
            }
            return null;
        }
        else
        {
            return null;
        }
    }
}
