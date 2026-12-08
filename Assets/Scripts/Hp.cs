using System;
using UnityEngine;

public class Hp : MonoBehaviour
{
    [SerializeField, Min(1f)] float maxHealth = 100f;

    float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public event Action<float> HealthChanged;
    public event Action Died;

    void Awake()
    {
        HpRestart();
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage))
        {
            return;
        }

        if (currentHealth <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        HealthChanged?.Invoke(currentHealth);

        Debug.Log($"{name} health: {currentHealth}/{maxHealth}", this);

        if (currentHealth <= 0f)
        {
            Died?.Invoke();
            Destroy(gameObject);
        }
    }

    public void HpRestart()
    {
        currentHealth = maxHealth;
        HealthChanged?.Invoke(currentHealth);
    }
}