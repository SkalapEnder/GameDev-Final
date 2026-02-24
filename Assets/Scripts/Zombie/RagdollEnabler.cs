using UnityEngine;

public class RagdollEnabler : MonoBehaviour
{
    [SerializeField]
    private Animator Animator;
    [SerializeField]
    private Transform RagdollRoot;
    [SerializeField]
    private bool StartRagdoll = false;
    // Only public for Ragdoll Runtime GUI for explosive force
    public Rigidbody[] Rigidbodies;
    private CharacterJoint[] Joints;
    private Collider[] Colliders;
    [SerializeField] private Rigidbody characterRb;
    [SerializeField] private Collider characterCollider;
    private bool isRagdolling = false;
    public bool IsRagdolling => isRagdolling;

    [SerializeField] private Rigidbody rootRb;

    int playerLayer;
    int ragdollLayer;

    private void Awake()
    {
        playerLayer = LayerMask.NameToLayer("Player");
        ragdollLayer = LayerMask.NameToLayer("Ragdoll");

        Rigidbodies = RagdollRoot.GetComponentsInChildren<Rigidbody>();
        Joints = RagdollRoot.GetComponentsInChildren<CharacterJoint>();
        Colliders = RagdollRoot.GetComponentsInChildren<Collider>();
        characterRb = GetComponent<Rigidbody>();
        characterCollider = GetComponent<Collider>();
        rootRb = RagdollRoot.gameObject.GetComponent<Rigidbody>();

        if (StartRagdoll)
        {
            EnableRagdoll(Vector3.zero, Vector3.zero);
        }
        else
        {
            EnableAnimator();
        }
    }

    public void EnableRagdoll(Vector3 impulse, Vector3 hitPoint)
    {
        if (IsRagdolling) return;
        isRagdolling = true;

        if (Animator) Animator.enabled = false;

        // Root should NOT fight ragdoll
        if (rootRb != null)
        {
            rootRb.linearVelocity = Vector3.zero;
            rootRb.angularVelocity = Vector3.zero;
            rootRb.isKinematic = true;
        }

        characterCollider.enabled = false;

        // Enable ragdoll bodies/colliders
        foreach (var col in Colliders)
            col.enabled = true;

        foreach (Rigidbody rb in Rigidbodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.detectCollisions = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Apply impulse to the closest ragdoll rigidbody (best feel)
        Rigidbody target = FindClosestBody(hitPoint);
        if (target != null)
            target.AddForceAtPosition(impulse, hitPoint, ForceMode.Impulse);
    }

    Rigidbody FindClosestBody(Vector3 point)
    {
        Rigidbody best = null;
        float bestDist = float.MaxValue;

        foreach (Rigidbody rb in Rigidbodies)
        {
            float d = (rb.worldCenterOfMass - point).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = rb;
            }
        }
        return best;
    }

    public void EnableAnimator()
    {
        isRagdolling = false;
        Physics.IgnoreLayerCollision(playerLayer, ragdollLayer, false);

        Animator.enabled = true;
        foreach (CharacterJoint joint in Joints)
        {
            joint.enableCollision = false;
        }
        foreach (Collider collider in Colliders)
        {
            collider.enabled = false;
        }
        foreach (Rigidbody rb in Rigidbodies)
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        characterRb.isKinematic = false;                // or keep kinematic if you use NavMeshAgent/CC
        characterRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }
}
