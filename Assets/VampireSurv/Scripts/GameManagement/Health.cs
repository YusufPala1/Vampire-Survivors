using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth { get; protected set; }
    public float currentHealth { get; protected set; }
    public bool isDead {  get; protected set; }

    public event Action<float, float> OnHealthChanged;
    public PlayerData playerData;


    protected void InitializeHealth(float baseMaxHealth)
    {
        maxHealth = baseMaxHealth;
        currentHealth = maxHealth;
        isDead = false;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDamage();
        if (currentHealth <= 0f)
        {
            Die();
        }
    }
    public virtual void Heal(float amount)
    {
        if(isDead) return;
        
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    protected virtual void OnDamage() { }
    public virtual void Die()
    {
        isDead = true;
    }
}
