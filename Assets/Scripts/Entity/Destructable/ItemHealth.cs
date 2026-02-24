using UnityEngine;

public class ItemHealth : MonoBehaviour, IHealth
{
    [SerializeField] private float health = 10f;

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
