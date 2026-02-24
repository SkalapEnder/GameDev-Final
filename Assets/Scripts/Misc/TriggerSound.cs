using UnityEngine;

public class TriggerSound : MonoBehaviour
{
    [SerializeField] private AudioSource[] audioSources;
    [SerializeField] private bool ToEnable = true;

    private void OnTriggerEnter(Collider other)
    {
        if (audioSources != null)
        {
            foreach (AudioSource source in audioSources)
                source.Play();
        }
        gameObject.SetActive(false);
    }
}
