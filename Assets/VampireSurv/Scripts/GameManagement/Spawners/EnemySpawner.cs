using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : GameManagement
{
    public List<GameObject> TEnemyPoolList;
    public List<GameObject> SPEnemyPoolList;
    private Transform player;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(_TEnemySpawner());
        StartCoroutine(_SPEnemySpawner());
    }
    IEnumerator _TEnemySpawner()
    {
        while (true)
        {
            if (!player.gameObject.activeInHierarchy) break;
            GameObject _Enemy = GetAvailableTEnemy();
            if(_Enemy != null)
            {
                _Enemy.transform.position = (Vector2)player.transform.position + (Random.insideUnitCircle.normalized * 12f);
                _Enemy.SetActive(true);
                
            }
            if(gameTime<75)
                yield return new WaitForSeconds(1.5f);
            else if (gameTime >= 75)
                yield return new WaitForSeconds(1f);
        }
    }
    IEnumerator _SPEnemySpawner()
    {
        yield return new WaitUntil(() => gameTime >= 50f);
        while (true)
        {
            if (!player.gameObject.activeInHierarchy) break;
            GameObject _Enemy = GetAvailableSPEnemy();
            if( _Enemy != null)
            {
                _Enemy.transform.position = (Vector2)player.transform.position + (Random.insideUnitCircle.normalized * 12f);
                _Enemy.SetActive(true);
            }
            if (gameTime > 50 && gameTime < 150)
            {
                yield return new WaitForSeconds(1.75f);
            }
            else if (gameTime > 150)
            {
                yield return new WaitForSeconds(1.25f);
            }
        }
    }
    private GameObject GetAvailableTEnemy()
    {
        for(int i= 0; i < TEnemyPoolList.Count; i++)
        {
            if (!TEnemyPoolList[i].activeInHierarchy)
            {
                return TEnemyPoolList[i];
            }
        }
        return null;
    }
    private GameObject GetAvailableSPEnemy()
    {
        for(int i= 0;i < SPEnemyPoolList.Count; i++)
        {
            if (!SPEnemyPoolList[i].activeInHierarchy)
            {
                return SPEnemyPoolList[i];
            }
        }
        return null;
    }
}
