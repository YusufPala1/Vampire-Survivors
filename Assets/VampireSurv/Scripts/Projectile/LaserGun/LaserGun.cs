using System.Collections;
using UnityEngine;

public class LaserGun : MonoBehaviour
{
    public Transform playerTransform;
    public LayerMask enemyLayer;
    public float scanRadius;
    public LineRenderer lineRenderer;
    public float cooldown;
    public float currentLaserThickness;
    [Header("Data")]
    public WeaponCardData LaserGunData;
    public PlayerXP playerXP;
    [Header("Laser Settings")]
    public float LaserThickness;
    public float thicknessPerLevel = 0.2f;

    private void Awake()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void OnEnable()
    {
        if(LaserGunData != null && LaserGunData.IsUnlocked)
            StartCoroutine(ChargeLaserGun());
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }
    
    private IEnumerator ChargeLaserGun()
    {
        while (true)
        {
            Transform _ClosestEnemy = GetClosestEnemy();
            if (_ClosestEnemy != null)
            {
                if (playerXP.currentLevel > 1)
                    currentLaserThickness = LaserGunData.currentEquipedCount * thicknessPerLevel;
                else
                    currentLaserThickness = 0.15f;
                LaserThickness = currentLaserThickness;
                Vector2 fireDirection = (_ClosestEnemy.position - playerTransform.position).normalized;
                StartCoroutine(ShootLaser(fireDirection));
            }
            yield return new WaitForSeconds(cooldown);
        }
    }
    private IEnumerator ShootLaser(Vector2 direction)
    {
        Vector2 startPos = playerTransform.position;
        Vector2 endPos = startPos + (direction * 30f);
        RaycastHit2D[] hits = Physics2D.CircleCastAll(startPos, LaserThickness, direction, 20f, enemyLayer);
        foreach (RaycastHit2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(LaserGunData.damage);
            }
        }


        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.startWidth = LaserThickness;
            lineRenderer.endWidth = LaserThickness;

            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);

            // Işını ekranda çok kısa bir an gösterip kapat
            yield return new WaitForSeconds(0.2f);
            lineRenderer.enabled = false;
        }
    }
    private Transform GetClosestEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(playerTransform.position, scanRadius,enemyLayer);

        Transform closestEnemy = null;
        float minSqrDistance = Mathf.Infinity;

        foreach(Collider2D hit in hitEnemies)
        {
            Vector2 directionToTarget = hit.transform.position-playerTransform.position;

            float sqrDistance = directionToTarget.sqrMagnitude;

            if(sqrDistance < minSqrDistance)
            {
                minSqrDistance = sqrDistance;
                closestEnemy = hit.transform;
            }
        }
        return closestEnemy;
    }
}
