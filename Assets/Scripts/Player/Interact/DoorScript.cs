using UnityEngine;

public class DoorScript : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private AudioSource doorSounder;
    [SerializeField] private AudioClip doorMoved;
    [SerializeField] private AudioClip doorStopped;
    [SerializeField] private AudioClip doorLocked;
    [SerializeField] private bool isLocked = false;
    [SerializeField] private bool interactable = true;

    private void Start()
    {
        doorAnimator = GetComponentInParent<Animator>();
    }

    public bool CanInteract()
    {
        return interactable;
    }

    public void Interact()
    {
        if (!isLocked) doorAnimator.SetTrigger("Interact");
        else doorAnimator.SetTrigger("Locked");
    }

    private void PlayMove()
    {
        doorSounder.clip = doorMoved;
        doorSounder.Play();
    }

    private void PlayStop() 
    {
        doorSounder.clip = doorStopped;
        doorSounder.Play();
    }

    private void PlayLock()
    {
        doorSounder.clip = doorLocked;
        doorSounder.Play();
    }
}
