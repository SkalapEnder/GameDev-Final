using UnityEngine;

public class ExplosionPush : MonoBehaviour
{
    public float force = 800f;
    public float upwardModifier = 0.5f;
    public ForceMode forceMode = ForceMode.Impulse;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;

        if (rb == null) return;

        Vector3 direction = (rb.position - transform.position).normalized;
        rb.AddForce(direction * force + Vector3.up * upwardModifier * force, forceMode);
    }
}
