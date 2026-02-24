using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Pivots")]
    [SerializeField] Transform pitchPivot;
    [SerializeField] Transform rollPivot;
    private float xRotation = 0f;
    private float currentRoll;

    [Header("Flashlight")]
    [SerializeField] Light flashlight;
    [SerializeField] AudioSource flashlightSound;
    [SerializeField] int flashlightIntensity = 5;

    [Header("Mouse Look")]
    [SerializeField] private float xSensivity = 30f;
    [SerializeField] private float ySensivity = 30f;
    [SerializeField] float pitchMin = -89f;
    [SerializeField] float pitchMax = 89f;

    [Header("Camera Roll")]
    [SerializeField] float maxRoll = 3f;
    [SerializeField] float rollSpeed = 4f;
    [SerializeField] float returnSpeed = 7f;

    [SerializeField] float recoilAmount = 2f;
    [SerializeField] float recoilReturnSpeed = 8f;

    float recoilOffset = 0f;

    private void Start()
    {
        flashlight.enabled = false;
    }

    void Update()
    {
        // Smoothly return recoil to 0 every frame
        recoilOffset = Mathf.MoveTowards(recoilOffset, 0f, recoilReturnSpeed * Time.deltaTime);
    }

    public void ProcessLook(Vector2 look)
    {
        float mouseX = look.x * xSensivity * Time.deltaTime;
        float mouseY = look.y * ySensivity * Time.deltaTime;

        // Pitch
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, pitchMin, pitchMax);

        float finalPitch = Mathf.Clamp(xRotation + recoilOffset, pitchMin, pitchMax);
        pitchPivot.localRotation = Quaternion.Euler(finalPitch, 0f, 0f);

        // Yaw (horizontal)
        transform.Rotate(Vector3.up * mouseX);
    }

    public void ProcessRoll(float strafeInput, float mouseX)
    {
        float targetRoll = (-strafeInput * maxRoll) + (-mouseX * 0.15f);
        targetRoll = Mathf.Clamp(targetRoll, -maxRoll, maxRoll);

        float speed = (Mathf.Abs(targetRoll) > 0.01f) ? rollSpeed : returnSpeed;
        currentRoll = Mathf.Lerp(currentRoll, targetRoll, speed * Time.deltaTime);

        rollPivot.localRotation = Quaternion.Euler(rollPivot.localEulerAngles.x, rollPivot.localEulerAngles.y, currentRoll);
    }

    public void AddRecoil(float amount)
    {
        recoilOffset += amount;
    }

    public void ToggleFlashlight()
    {
        flashlight.enabled = !flashlight.enabled;
        flashlight.intensity = flashlight.enabled ? flashlightIntensity : 0;
        flashlightSound.Play();
    }
}
