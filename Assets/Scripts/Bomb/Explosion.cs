using Unity.Cinemachine;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private SphereCollider explosionArea;
    [SerializeField] private float explosionPower;
    [SerializeField] private float explosionRadius;
    [SerializeField] private Light explosionLight;
    [SerializeField] private ParticleSystem explosionParticleSystem;
    [SerializeField] private ParticleSystem[] particles;

    private Animator animator;
    private MeshRenderer meshRenderer;
    private CinemachineImpulseSource impulseSource;
    private bool isOnlyOne = false;

    private void OnValidate()
    {
        if(explosionArea != null)
        {
            explosionArea.radius = explosionRadius;
        }
        soundSource.minDistance = 2 * explosionRadius;
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        meshRenderer = GetComponent<MeshRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Phase1()
    {
        if (explosionArea != null) explosionArea.enabled = true;
        if (meshRenderer != null) meshRenderer.enabled = false;
        impulseSource.GenerateImpulse();
        explosionParticleSystem.Play();
        float time = 0f;
        while (time <= 0.5f)
        {
            time += Time.deltaTime;
            explosionLight.intensity = time * 10;
        }

    }

    

    public void Phase2() 
    {
        if (explosionArea != null)
        {
            explosionArea.enabled = false;
        }

        explosionLight.intensity = 0;
        soundSource.Play();

        foreach (var particle in particles)
        {
            particle.Play();
        }
    }

    // For demonstration
    public void Phase1Only()
    {
        isOnlyOne = true;
        animator.SetBool("isOnlyOne", isOnlyOne);
        animator.SetTrigger("isBooming");
    }

    public void Phase2Only()
    {
        isOnlyOne = true;
        animator.SetBool("isOnlyOne", isOnlyOne);
        animator.SetTrigger("isBoomingFull");
    }

    public void PhaseEnd()
    {
        animator.SetBool("isOnlyOne", false);
        meshRenderer.enabled = true;
    }

    public void Phase3()
    {
        animator.SetTrigger("isBooming");
    }
}
