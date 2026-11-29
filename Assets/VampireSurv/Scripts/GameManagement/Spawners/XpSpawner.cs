using System.Collections.Generic;
using UnityEngine;

public class XpSpawner : MonoBehaviour
{
    private List<GameObject> SmallXpList = new();
    private List<GameObject> MediumXpList = new();
    private List<GameObject> HugeXpList = new();

    public XpList _XpList;
    private void Awake()
    {
        Transform small = GameObject.Find("Pools/xpPool/Small").transform;
        Transform medium = GameObject.Find("Pools/xpPool/Medium").transform;
        Transform huge = GameObject.Find("Pools/xpPool/Huge").transform;

        foreach (Transform child in small)
            SmallXpList.Add(child.gameObject);

        foreach (Transform child in medium)
            MediumXpList.Add(child.gameObject);

        foreach (Transform child in huge)
            HugeXpList.Add(child.gameObject);
    }

    public void SpawnXpForTriangles(Vector2 spawnPosition)
    {
        int PosibilityOfXp = Random.Range(0, 100);
        if (PosibilityOfXp < 15 && PosibilityOfXp > 10)
            SpawnAvailableHugeXp(spawnPosition);
        else if (PosibilityOfXp < 33)
            SpawnAvailableMediumXp(spawnPosition);
        else
            SpawnAvailableSmallXp(spawnPosition);
    }
    public void SpawnXpForSpheres(Vector2 spawnPosition)
    {
        int PosibilityOfXp = Random.Range(0, 100);
        if (PosibilityOfXp <16 )
            SpawnAvailableHugeXp(spawnPosition);
        else if (PosibilityOfXp <60)
            SpawnAvailableMediumXp(spawnPosition);
        else
            SpawnAvailableSmallXp(spawnPosition);
    }
    public void SpawnXpForSBoss(Vector2 spawnPosition)
    {
        SpawnAvailableHugeXp(spawnPosition);
    }
    public void SpawnXpForTBoss(Vector2 spawnPosition)
    {
        SpawnAvailableHugeXp(spawnPosition);
    }


    private void SpawnAvailableSmallXp(Vector2 spawnPosition)
    {
        foreach (GameObject xp in SmallXpList)
        {
            if (!xp.activeSelf)
            {
                xp.transform.position = spawnPosition;
                xp.SetActive(true);
                _XpList.AllXpList.Add(xp);
                return;
            }
        }
    }

    private void SpawnAvailableMediumXp(Vector2 spawnPosition)
    {
        foreach (GameObject xp in MediumXpList)
        {
            if (!xp.activeSelf)
            {
                xp.transform.position = spawnPosition;
                xp.SetActive(true);
                _XpList.AllXpList.Add(xp);
                return;
            }
        }
    }

    private void SpawnAvailableHugeXp(Vector2 spawnPosition)
    {
        foreach (GameObject xp in HugeXpList)
        {
            if (!xp.activeSelf)
            {
                xp.transform.position = spawnPosition;
                xp.SetActive(true);
                _XpList.AllXpList.Add(xp);
                return;
            }
        }
    }

}