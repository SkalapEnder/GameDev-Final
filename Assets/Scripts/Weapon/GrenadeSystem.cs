using System.Collections;
using UnityEngine;

public class GrenadeSystem : MonoBehaviour
{
    [Header("Explosion")]
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] float delay = 3f;
    [SerializeField] float radius = 5f;
    [SerializeField] float damage = 40f;
    [SerializeField] float force = 600f;
    [SerializeField] LayerMask damageMask;
    [SerializeField] float vfxLife = 4f;

    bool exploded;

    void Start()
    {
        StartCoroutine(ExplodeRoutine());
    }

    IEnumerator ExplodeRoutine()
    {
        yield return new WaitForSeconds(delay);
        Explode();
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;

        Vector3 center = transform.position;

        if (explosionPrefab)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(fx, vfxLife);
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, radius, damageMask);

        foreach (Collider hit in hits)
        {
            Vector3 closest = hit.ClosestPoint(center);
            float distance = Vector3.Distance(center, closest);

            float t = Mathf.Clamp01(distance / radius);

            float scaledDamage = Mathf.Lerp(damage, 0f, t);

            if (scaledDamage < 1f)
                scaledDamage = 1f;

            // Damage
            IHealth hp = hit.GetComponentInParent<IHealth>();
            if (hp != null)
                hp.TakeDamage(scaledDamage);

            Rigidbody rb = hit.attachedRigidbody;
            if (rb != null)
                rb.AddExplosionForce(force * (1f - t), center, radius);
        }

        Destroy(gameObject);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
#endif
}
