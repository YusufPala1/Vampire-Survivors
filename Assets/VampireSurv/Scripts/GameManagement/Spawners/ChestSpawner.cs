using System;
using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    public List<Transform> ChestSpawnPositionsList;
    public List<GameObject> ChestsList;
    public List<Transform> OccupiedPositionList;
    private void Update()
    {
        SpawnChests(); 
    }
    private void SpawnChests()
    {
        if (ChestsList != null && ChestSpawnPositionsList != null)
        {
            
            for(int i = 0; i < ChestsList.Count; i++)
            {
                
                if (!ChestsList[i].activeInHierarchy)
                {
                    Transform freeSpot = GetRandomAvailablePosition();
                    if (freeSpot != null)
                    {
                        ChestsList[i].transform.position = freeSpot.position;
                        ChestsList[i].SetActive(true);
                        OccupiedPositionList.Add(freeSpot);
                    }
                }
            }
        }
    }

    private Transform GetRandomAvailablePosition()
    {
        List<Transform> availableSpots = new();
        for(int i =0; i < ChestSpawnPositionsList.Count; i++)
        {
            if (!OccupiedPositionList.Contains(ChestSpawnPositionsList[i]))
            {
                availableSpots.Add(ChestSpawnPositionsList[i]);
            }

        }
        if(availableSpots.Count > 0)
        {
            return availableSpots[UnityEngine.Random.Range(0, availableSpots.Count)];
        }
        return null;
    }
    public void FreePosition(Vector3 brokenChestPos)
    {
        for(int i = 0;i < OccupiedPositionList.Count; i++)
        {
            if(Vector3.Distance(OccupiedPositionList[i].position, brokenChestPos) < .2f)
            {
                OccupiedPositionList.RemoveAt(i);
                break;
            }
        }
    }
}
