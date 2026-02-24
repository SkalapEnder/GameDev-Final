using UnityEngine;

public class ImpactSounder : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] clips;

    private void Awake()
    {
        source.clip = clips[Random.Range(0, clips.Length)];
        source.Play();
    }
}
