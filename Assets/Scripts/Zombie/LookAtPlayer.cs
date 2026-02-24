using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform player;

    [Header("Settings")]
    [SerializeField] float lookRange = 20f;
    [SerializeField] float turnSpeed = 5f;

    [Header("Rotation")]
    [SerializeField] bool lockY = true; // keep enemy upright

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > lookRange) return;

        Vector3 dir = player.position - transform.position;

        if (lockY)
            dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            turnSpeed * Time.deltaTime
        );
    }
}
