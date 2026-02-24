using UnityEngine;

public class FpsLookWithRoll : MonoBehaviour
{
    [Header("Pivots")]
    [SerializeField] Transform pitchPivot;  // YawPivot/PitchPivot
    [SerializeField] Transform rollPivot;   // PitchPivot/RollPivot (camera only)

    [Header("Mouse Look")]
    [SerializeField] float sensitivity = 15f;
    [SerializeField] float pitchMin = -89f;
    [SerializeField] float pitchMax = 89f;

    [Header("Camera Roll")]
    [SerializeField] float maxRoll = 3f;
    [SerializeField] float rollSpeed = 4f;
    [SerializeField] float returnSpeed = 7f;

    float pitch;
    float currentRoll;

    void Start()
    {
        // Optional: lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Look(Vector2 input)
    {
        // --- Mouse look ---
        float mouseX = input.x * sensitivity;
        float mouseY = input.y * sensitivity;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        pitchPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // --- Roll from strafe input (A/D) ---
        float strafe = input.x;
        float targetRoll = -strafe * maxRoll;

        float s = Mathf.Abs(strafe) > 0.01f ? rollSpeed : returnSpeed;
        currentRoll = Mathf.Lerp(currentRoll, targetRoll, s * Time.deltaTime);

        rollPivot.localRotation = Quaternion.Euler(0f, 0f, currentRoll);
    }
}
