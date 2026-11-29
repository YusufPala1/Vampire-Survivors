using UnityEngine;

public class PlayerHealth : Health
{
    public PlayerData _PlayerData;
    private DamageFlash _damageFlash;
    private void Awake()
    {
        _damageFlash = GetComponent<DamageFlash>();
    }
    private void Start()
    {
        InitializeHealth(_PlayerData.MaxHealth);
        _PlayerData.Health=currentHealth;
    }
    public override void TakeDamage(float damage)
    {
        maxHealth = _PlayerData.MaxHealth;
        base.TakeDamage(damage);
        _PlayerData.Health = currentHealth;
    }
    public override void Heal(float amount)
    {
        base.Heal(amount);
        _PlayerData.Health = currentHealth;
    }
    protected override void OnDamage()
    {
        base.OnDamage();
        _damageFlash.Flash();
        
    }
    public override void Die()
    {
        base.Die();
        gameObject.SetActive(false);
        Time.timeScale = 0f;
    }
}
