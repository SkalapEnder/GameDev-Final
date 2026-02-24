using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Footsteps : MonoBehaviour
{
    [Header("Audio Sources (legs)")]
    [SerializeField] AudioSource leftFoot;
    [SerializeField] AudioSource rightFoot;

    [Header("Default Clips (fallback)")]
    [SerializeField] AudioClip[] defaultClips;

    [Header("Surface Clips")]
    [SerializeField] AudioClip[] metalClips;
    [SerializeField] AudioClip[] woodClips;
    [SerializeField] AudioClip[] tileClips;
    [SerializeField] AudioClip[] dirtClips;

    [Header("Timing")]
    [SerializeField] float walkInterval = 0.5f;
    [SerializeField] float sprintInterval = 0.28f;
    [SerializeField] float crouchInterval = 0.8f;

    [Header("Surface Detection")]
    [SerializeField] float groundCheckDistance = 1.2f;
    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] LayerMask groundMask = ~0; // everything by default

    CharacterController controller;

    float stepTimer;
    bool useLeft = true;

    public bool IsCrouching { get; set; }
    public bool IsSprinting { get; set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (!controller.isGrounded) return;

        Vector3 vel = controller.velocity;
        vel.y = 0f;

        if (vel.magnitude < 0.1f)
        {
            stepTimer = 0f;
            return;
        }

        float interval =
            IsCrouching ? crouchInterval :
            IsSprinting ? sprintInterval :
            walkInterval;

        stepTimer += Time.deltaTime;

        if (stepTimer >= interval)
        {
            PlayStep();
            stepTimer = 0f;
        }
    }

    void PlayStep()
    {
        AudioClip[] clips = GetSurfaceClips();
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        AudioSource src = useLeft ? leftFoot : rightFoot;

        // Volume scales with speed (tweak divisor to taste)
        Vector3 v = controller.velocity; v.y = 0f;
        src.volume = Mathf.Clamp01(v.magnitude / 5f);

        src.pitch = Random.Range(0.95f, 1.05f);
        src.PlayOneShot(clip);

        useLeft = !useLeft;
    }

    AudioClip[] GetSurfaceClips()
    {
        // Cast from just above feet to avoid starting inside ground
        Vector3 origin = transform.position + Vector3.up * 0.2f;

        if (Physics.SphereCast(origin, groundCheckRadius, Vector3.down,
                out RaycastHit hit, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore))
        {
            int layer = hit.collider.gameObject.layer;

            if (layer == LayerMask.NameToLayer("Metal")) return (metalClips != null && metalClips.Length > 0) ? metalClips : defaultClips;
            if (layer == LayerMask.NameToLayer("Wood")) return (woodClips != null && woodClips.Length > 0) ? woodClips : defaultClips;
            if (layer == LayerMask.NameToLayer("Tile")) return (tileClips != null && tileClips.Length > 0) ? tileClips : defaultClips;
            if (layer == LayerMask.NameToLayer("Grass")) return (tileClips != null && tileClips.Length > 0) ? dirtClips : defaultClips;
        }

        return defaultClips;
    }
}
