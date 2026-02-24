using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void ProcessAnimation(Vector2 input)
    {
        Vector3 wishDir = (transform.right * input.x + transform.forward * input.y);
        wishDir = Vector3.ClampMagnitude(wishDir, 1f);
        animator.SetFloat("PlayerVelo", wishDir.x);
    }
}
