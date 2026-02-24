using UnityEngine;

public class WeaponWallAvoidance : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Transform cam;

    [Header("Cast")]
    [SerializeField] float checkDistance = 0.6f;
    [SerializeField] float sphereRadius = 0.15f;
    [SerializeField] LayerMask wallMask;

    [Header("Pushback")]
    [SerializeField] float maxPushBack = 0.35f;
    [SerializeField] float smooth = 12f;

    Vector3 baseLocalPos;
    float currentPush; // smooth value

    void Awake()
    {
        baseLocalPos = transform.localPosition;
    }

    void LateUpdate()
    {
        float targetPush = 0f;

        // SphereCast detects walls near center AND near edges/corners
        if (Physics.SphereCast(
                cam.position,
                sphereRadius,
                cam.forward,
                out RaycastHit hit,
                checkDistance,
                wallMask,
                QueryTriggerInteraction.Ignore))
        {
            // 0..1 where 1 means "very close to wall"
            float closeness = 1f - (hit.distance / checkDistance);
            targetPush = Mathf.Clamp01(closeness) * maxPushBack;
        }

        // Smooth push amount
        currentPush = Mathf.Lerp(currentPush, targetPush, smooth * Time.deltaTime);

        // Move weapon backward in local space
        transform.localPosition = baseLocalPos + Vector3.back * currentPush;
    }
}
