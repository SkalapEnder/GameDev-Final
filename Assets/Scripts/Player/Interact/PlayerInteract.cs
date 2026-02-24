using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] float interactDistance = 3f;
    [SerializeField] LayerMask interactMask;
    [SerializeField] bool DrawRay = false;

    [Header("Sounds")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip accessSound;
    [SerializeField] AudioClip denySound;

    private InputManager inputManager;

    void Start()
    {
        inputManager = GetComponent<InputManager>();
    }

    private void Update()
    {
        if (inputManager != null)
            if (inputManager.onFoot.Interact.triggered)
                TryInteract(); 
    }

    public void TryInteract()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.CanInteract())
            {
                interactable.Interact();
                PlayAccess();
            }
            else
            {
                PlayDeny();
            }
        }
        else
        {
            PlayDeny();
        }
    }

    void PlayAccess()
    {
        if (accessSound != null)
            audioSource.PlayOneShot(accessSound);
    }

    void PlayDeny()
    {
        if (denySound != null)
            audioSource.PlayOneShot(denySound);
    }
}
