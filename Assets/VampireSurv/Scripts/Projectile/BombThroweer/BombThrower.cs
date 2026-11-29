using System;
using System.Collections;
using UnityEngine;

public class BombThrower : MonoBehaviour
{
    [Header("Settings")]
    public LayerMask enemyLayer;
    public Transform playerTransform;
    public float MaxDistance;
    public float Radius;
    public float BombingDuration;
    public float Cooldown;
    private float totalDamage = 20;
    [Header("Data")]
    public WeaponCardData BombThrowerCardData;//Damage,Count

    private void Awake()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void OnEnable()
    {
        if (BombThrowerCardData != null && BombThrowerCardData.IsUnlocked)
        {
            StartCoroutine(StartBombing());
        }
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator StartBombing()
    {
        while (true)
        {
            Vector3 TargetCircleCenter = SpawnHelper.GetRandomInViewPosition(playerTransform, MaxDistance);
            CircleDrawer.DrawCircle(TargetCircleCenter, Radius, BombingDuration);
            yield return new WaitForSeconds(BombingDuration);
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(new Vector2(TargetCircleCenter.x,TargetCircleCenter.y),Radius,enemyLayer);
            if(BombThrowerCardData.currentEquipedCount >1)
                totalDamage = BombThrowerCardData.damage + ((BombThrowerCardData.currentEquipedCount - 1) * 10f);
            BombThrowerCardData.damage = totalDamage;
            foreach (Collider2D enemy in hitEnemies)
            {
                if (enemy.TryGetComponent<EnemyHealth>(out EnemyHealth targetHealth))
                {
                    targetHealth.TakeDamage(totalDamage);
                }
            }
            yield return new WaitForSeconds(Cooldown);
        }
    }
}
