using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.Rendering;

public class AudioSettings : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text percentText;

    [Header("Audio")]
    [SerializeField] private AudioMixer mixer;

    [Tooltip("Name of exposed parameter in AudioMixer, e.g. MasterVolume, MusicVolume, SfxVolume, UiVolume")]
    [SerializeField] private string exposedParam = "MasterVolume";

    [Tooltip("PlayerPrefs key (can be same as exposedParam).")]
    [SerializeField] private string prefsKey = "MasterVolume";

    [Header("Defaults")]
    [SerializeField, Range(0f, 1f)] private float defaultLinear = 1f;

    private const float MinLinear = 0.0001f;

    private void Reset()
    {
        slider = GetComponent<Slider>();
        prefsKey = exposedParam;
    }

    private void Awake()
    {
        if (!slider) slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        // Load saved linear value
        float linear = PlayerPrefs.GetFloat(prefsKey, defaultLinear);

        // Set slider without double-calling OnValueChanged
        slider.SetValueWithoutNotify(linear);

        Apply(linear);
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private void OnSliderChanged(float linear)
    {
        Apply(linear);
        PlayerPrefs.SetFloat(prefsKey, linear);
    }

    private void Apply(float linear)
    {
        float db = LinearToDb(linear);
        mixer.SetFloat(exposedParam, db);

        if (percentText)
            percentText.text = Mathf.RoundToInt(linear * 100f) + "%";
    }

    private float LinearToDb(float linear)
    {
        linear = Mathf.Clamp(linear, MinLinear, 1f);
        return Mathf.Log10(linear) * 20f;
    }

    // Optional if you ever want to read back from mixer:
    private float DbToLinear(float db)
    {
        return Mathf.Pow(10f, db / 20f);
    }

}
