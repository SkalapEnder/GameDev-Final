using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IHealth
{
    public static event Action<int, int> OnHealthChanged;
    public event Action OnDied;
    private bool isDead = false;

    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currHealth = 100;
    [SerializeField] private AudioSource painSource;
    [SerializeField] private AudioClip painSound;
    [SerializeField] private AudioClip deathSound;

    public int Health => currHealth;
    
    private void Awake()
    {
        currHealth = maxHealth;

        OnHealthChanged?.Invoke(currHealth, maxHealth);
    }

    public void Die()
    {
        isDead = true;
        OnDied?.Invoke();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currHealth -= Mathf.CeilToInt(damage);
        currHealth = Mathf.Clamp(currHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(currHealth, maxHealth);

        if (currHealth <= 0) { Die(); return; }
        painSource.PlayOneShot(painSound);
    }

    public void Heal(int amount)
    {
        currHealth = Mathf.Clamp(currHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currHealth, maxHealth);
    }
}
