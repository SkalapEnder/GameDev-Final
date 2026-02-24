using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void ProcessAnimation(Vector2 input)
    {
        float movement = Mathf.Abs(input.magnitude);
        animator.SetFloat("PlayerVelo", movement);
    }
}
