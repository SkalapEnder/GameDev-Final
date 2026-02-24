using System.Collections;
using UnityEngine;

public class Flicker : MonoBehaviour
{
    [Header("Pattern")]
    [TextArea]
    public string pattern = "HELLO";

    [Header("Timing")]
    public float letterDuration = 0.12f;
    public float spaceDuration = 0.3f;

    [Header("Light")]
    public Light targetLight;
    public float maxIntensity = 3f;

    Coroutine routine;

    void Awake()
    {
        if (!targetLight)
            targetLight = GetComponent<Light>();

        maxIntensity = targetLight.intensity;
    }

    void OnEnable()
    {
        routine = StartCoroutine(FlickerRoutine());
    }

    void OnDisable()
    {
        if (routine != null)
            StopCoroutine(routine);
    }

    IEnumerator FlickerRoutine()
    {
        while (true)
        {
            foreach (char c in pattern.ToUpper())
            {
                if (c == ' ')
                {
                    SetIntensity(0f);
                    yield return new WaitForSecondsRealtime(spaceDuration);
                    continue;
                }

                float value = LetterTo01(c);
                SetIntensity(value);

                yield return new WaitForSecondsRealtime(letterDuration);
            }
        }
    }

    float LetterTo01(char c)
    {
        if (c < 'A' || c > 'Z')
            return 0f;

        // A = 0, Z = 25
        float t = (c - 'A') / 25f;
        return Mathf.Clamp01(t);
    }

    void SetIntensity(float normalized)
    {
        if (!targetLight) return;
        targetLight.intensity = normalized * maxIntensity;
    }
}
