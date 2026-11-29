using UnityEngine;

public class EnemyHealth : Health
{
    public EnemyData _EnemyData;
    public GameManagement GameManager;
    private DamageFlash _damageFlash;
    private XpSpawner _spawner;
    private void Awake()
    {
        _damageFlash = GetComponent<DamageFlash>();
        _spawner = GetComponent<XpSpawner>();

    }

    protected virtual void OnEnable()
    {
        if( _EnemyData != null)
        {
            InitializeHealth(_EnemyData.Health); 
        }
    }
    protected override void OnDamage()
    {
        base.OnDamage();
        if(_damageFlash != null)
        {
            _damageFlash.Flash();
        }
    }
    public override void Die()
    {
        base.Die();
        if(_EnemyData.Name == "Triangle Enemy")
        {
            _spawner.SpawnXpForTriangles(transform.position);
            GameManager.TotalKillCount++;

        }
        else if(_EnemyData.Name == "Sphere Enemy")
        {
            _spawner.SpawnXpForSpheres(transform.position);
            GameManager.TotalKillCount++;
        }
        //else if(_EnemyData.Name == "Sqaure Enemy")
        //    _spawner.SpawnXpForSqaueres(transform.position);
        else if (_EnemyData.Name == "Triangle Enemy Boss")
        {
            _spawner.SpawnXpForTBoss(transform.position);
            GameManager.TotalKillCount++;
        }
        else if(_EnemyData.Name == "Sphere Enemy Boss")
        {
            _spawner.SpawnXpForSBoss(transform.position);
            GameManager.TotalKillCount++;
        }
        
        gameObject.SetActive(false);
        
    }
}
