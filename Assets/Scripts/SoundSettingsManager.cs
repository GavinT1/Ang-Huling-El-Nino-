using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettingsManager : MonoBehaviour
{
    [Header("Audio Mixer Reference")]
    [Tooltip("Drag your MainMixer asset here")]
    public AudioMixer mainMixer;

    [Header("UI Sliders (Drag from your SETTINGS Panel)")]
    public Slider masterSlider;
    public Slider ambienceSlider; // Controls Cave / Rain audio
    public Slider sfxSlider;      // Controls Footsteps, Pickups, Water Death, UI

    [Header("Exposed Parameter Names (Must match MainMixer exactly)")]
    public string masterParam = "MasterVolume";
    public string ambienceParam = "AmbienceVolume";
    public string sfxParam = "SFXVolume";

    private const string MASTER_KEY = "Settings_MasterVolume";
    private const string AMBIENCE_KEY = "Settings_AmbienceVolume";
    private const string SFX_KEY = "Settings_SFXVolume";

    private void Start()
    {
        // Load saved volumes (default to 1.0 = full volume if first time playing)
        float savedMaster = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float savedAmbience = PlayerPrefs.GetFloat(AMBIENCE_KEY, 1f);
        float savedSFX = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        // Configure slider bounds and apply saved values
        SetupSlider(masterSlider, savedMaster, SetMasterVolume);
        SetupSlider(ambienceSlider, savedAmbience, SetAmbienceVolume);
        SetupSlider(sfxSlider, savedSFX, SetSFXVolume);

        // Apply to AudioMixer immediately on scene load
        ApplyMixerVolume(masterParam, savedMaster);
        ApplyMixerVolume(ambienceParam, savedAmbience);
        ApplyMixerVolume(sfxParam, savedSFX);
    }

    private void SetupSlider(Slider slider, float initialValue, UnityEngine.Events.UnityAction<float> callback)
    {
        if (slider == null) return;

        slider.minValue = 0.0001f; // Prevents Log10(0) = -Infinity
        slider.maxValue = 1f;
        slider.value = initialValue;

        slider.onValueChanged.RemoveListener(callback);
        slider.onValueChanged.AddListener(callback);
    }

    public void SetMasterVolume(float value)
    {
        ApplyMixerVolume(masterParam, value);
        PlayerPrefs.SetFloat(MASTER_KEY, value);
    }

    public void SetAmbienceVolume(float value)
    {
        ApplyMixerVolume(ambienceParam, value);
        PlayerPrefs.SetFloat(AMBIENCE_KEY, value);
    }

    public void SetSFXVolume(float value)
    {
        ApplyMixerVolume(sfxParam, value);
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    private void ApplyMixerVolume(string parameterName, float sliderValue)
    {
        if (mainMixer == null || string.IsNullOrEmpty(parameterName)) return;

        // Converts linear slider (0.0001 to 1) into logarithmic decibels (-80 dB to 0 dB)
        float clamped = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float dB = Mathf.Log10(clamped) * 20f;
        mainMixer.SetFloat(parameterName, dB);
    }

    public void ResetToDefault()
    {
        SetMasterVolume(1f);
        SetAmbienceVolume(1f);
        SetSFXVolume(1f);

        if (masterSlider != null) masterSlider.value = 1f;
        if (ambienceSlider != null) ambienceSlider.value = 1f;
        if (sfxSlider != null) sfxSlider.value = 1f;
    }
}