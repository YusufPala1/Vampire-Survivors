using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : GameManagement
{
    public List<GameObject> TBossPool;
    //public List<GameObject> SBossPool;
    public Transform playerTransform;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(_BossSpawner());
    }
    private IEnumerator _BossSpawner()
    {
        yield return new WaitUntil(() => gameTime >= 90f);

        while (true)
        {
            if (!playerTransform.gameObject.activeInHierarchy) break;

            GameObject _SBoss = GetAvailableSPEnemy();
            _SBoss.transform.position = (Vector2)playerTransform.position + (Random.insideUnitCircle.normalized * 14f);
            _SBoss.SetActive(true);
            yield return new WaitForSeconds(30);
        }
    }

    private GameObject GetAvailableSPEnemy()
    {
        for (int i = 0; i < TBossPool.Count; i++)
        {
            if (!TBossPool[i].activeInHierarchy)
            {
                return TBossPool[i];
            }
        }
        return null;
    }
}
