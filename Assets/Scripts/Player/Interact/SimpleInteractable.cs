using UnityEngine;
using UnityEngine.Events;

public class SimpleInteractable : MonoBehaviour, IInteractable
{
    [Header("State")]
    [SerializeField] bool interactable = true;
    [SerializeField] bool startPlay = true;
    [SerializeField] AudioSource audioSource;
    [SerializeField] Light[] lights;
    private bool playing = true;

    private void Start()
    {
        //playing = startPlay ? true : false;
    }

    public bool CanInteract()
    {
        return interactable;
    }

    public void Interact()
    {
        if (playing && audioSource != null)
        {
            audioSource.Pause();
            playing = false;
            foreach (Light light in lights) light.enabled = false;
        } 
        else if (!playing && audioSource != null) 
        { 
            audioSource.Play();
            playing = true;
            foreach (Light light in lights) light.enabled = true;
        }
    }

    // Inputs (can be called from other objects)
    public void Enable()
    {
        interactable = true;
    }

    public void Disable()
    {
        interactable = false;
    }

    public void Toggle()
    {
        interactable = !interactable;
    }
}
