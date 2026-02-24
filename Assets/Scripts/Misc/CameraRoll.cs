using UnityEngine;

public class CameraRoll : MonoBehaviour
{
    [Header("Roll")]
    [SerializeField] float maxRoll = 8f;      // degrees
    [SerializeField] float rollSpeed = 10f;   // how fast it tilts
    [SerializeField] float returnSpeed = 12f; // how fast it recenters

    float currentRoll;

    public void ApplyRoll(float strafeInput, float mouseX)
    {
        float targetRoll = (-strafeInput * maxRoll) + (-mouseX * 0.15f);
        targetRoll = Mathf.Clamp(targetRoll, -maxRoll, maxRoll);

        float speed = (Mathf.Abs(targetRoll) > 0.01f) ? rollSpeed : returnSpeed;
        currentRoll = Mathf.Lerp(currentRoll, targetRoll, speed * Time.deltaTime);

        transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, transform.localEulerAngles.y, currentRoll);
    }

}
