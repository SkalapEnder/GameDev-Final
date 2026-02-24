using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IHealth
{
    public event Action OnDied;

    [SerializeField] private float health = 10f;
    [SerializeField] private RagdollEnabler ragdoll;
    public bool IsDead = false;

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        health -= damage;
        if (health < 0) Die();
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;

        OnDied?.Invoke();
    }
}
