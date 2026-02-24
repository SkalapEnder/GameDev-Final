using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public CinemachineVirtualCamera vcam;
    CinemachineBasicMultiChannelPerlin noise;

    float shakeTimer;
    float shakeTimerTotal;

    float startIntensity;

    void Awake()
    {
        noise = vcam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
    }

    public void ShakeCamera(float intensity, float duration)
    {
        startIntensity = intensity;
        shakeTimerTotal = duration;
        shakeTimer = duration;

        noise.AmplitudeGain = intensity;
    }

    void Update()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;

            noise.AmplitudeGain = Mathf.Lerp(
                startIntensity,
                0f,
                1 - (shakeTimer / shakeTimerTotal)
            );
        }
    }
}
