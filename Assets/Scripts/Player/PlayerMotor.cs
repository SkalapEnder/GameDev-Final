 using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;
    private bool isCrouching;
    private bool isSprinting;
    private bool isGrounded;
    private float actualSpeed;

    public bool IsGrounded => isGrounded;

    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 15f;

    [SerializeField] private float crouchHeight = 0.5f;
    [SerializeField] private float crouchSpeed = 2.5f;

    [SerializeField] private float standHeight = 2f;
    [SerializeField] private float walkSpeed = 6f;
    [SerializeField] private float runSpeed = 10f;

    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float jumpHeight = 1.2f;

    private Footsteps footsteps;

    Vector3 horizontalVel;
    Vector3 verticalVel;

    float standCenterY;
    float crouchCenterY;

    float targetHeight;

    void Start()
    {
        actualSpeed = walkSpeed;
        controller = GetComponent<CharacterController>();
        footsteps = GetComponent<Footsteps>();

        standCenterY = standHeight * 0.5f;
        crouchCenterY = crouchHeight * 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;

        if (!isGrounded)
            return;

        actualSpeed = isSprinting ? runSpeed : walkSpeed;
        actualSpeed = isCrouching ? crouchSpeed : actualSpeed;
        
        
    }

    public void ProcessMove(Vector2 input)
    {
        // --- 1) Target horizontal velocity (XZ) ---
        Vector3 wishDir = (transform.right * input.x + transform.forward * input.y);
        wishDir = Vector3.ClampMagnitude(wishDir, 1f);

        Vector3 targetHoriz = wishDir * actualSpeed;

        // Smooth accel/decel on XZ only
        float accelRate = (targetHoriz.sqrMagnitude > 0.0001f) ? acceleration : deceleration * (actualSpeed / walkSpeed);

        // Lerp is okay, but MoveTowards is usually more consistent:
        horizontalVel = Vector3.MoveTowards(horizontalVel, targetHoriz, accelRate * Time.deltaTime);

        // --- 2) Vertical (gravity + jump) ---
        bool grounded = controller.isGrounded;

        if (grounded && verticalVel.y < 0f)
            verticalVel.y = -2f;  // stick to ground

        verticalVel.y += gravity * Time.deltaTime;

        // --- 3) Move ONCE and read collision flags ---
        Vector3 total = horizontalVel + verticalVel;
        CollisionFlags flags = controller.Move(total * Time.deltaTime);

        // --- 4) Ceiling hit fix (prevents “sticking”) ---
        if ((flags & CollisionFlags.Above) != 0 && verticalVel.y > 0f)
            verticalVel.y = 0f;
    }

    public void Jump()
    {
        if(isGrounded) 
        {
            verticalVel.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    public void SetCrouch(bool crouching)
    {
        //float prevHeight = controller.height;
        //Vector3 prevCenter = controller.center;

        isCrouching = crouching;

        controller.height = crouching ? crouchHeight : standHeight;

       
        //controller.center = new Vector3(prevCenter.x, (crouching ? crouchCenterY : standCenterY), prevCenter.z);

        // Small nudge upward to cancel the “sink” after resize (helps on slopes)
        //float delta = (prevHeight - controller.height) * 0.5f;
        //controller.Move(Vector3.up * delta);
    }

    public void SetSprint(bool sprinting)
    {
        isSprinting = sprinting;
        footsteps.IsSprinting = sprinting;

        if (sprinting) actualSpeed = runSpeed;
        else actualSpeed = walkSpeed;        
    }
}
