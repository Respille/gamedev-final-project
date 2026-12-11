using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
    private static readonly float defaultBrightness = 50f;
    private static readonly float defaultVolume = 50f;

    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioMixer audioMixer;

    private void OnEnable()
    {
        brightnessSlider.onValueChanged.AddListener(SetBrightness);
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDisable()
    {
        brightnessSlider.onValueChanged.RemoveListener(SetBrightness);
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
    }

    public void InitializeSettings()
    {
        float brightness = PlayerPrefs.GetFloat("Brightness", defaultBrightness);
        float volume = PlayerPrefs.GetFloat("Volume", defaultVolume);
        SetBrightness(brightness);
        SetVolume(volume);
        brightnessSlider.value = brightness;
        volumeSlider.value = volume;
    }

    private void SetBrightness(float brightness)
    {
        PlayerPrefs.SetFloat("Brightness", brightness);
        PersistentGlobalVolume.SetBrightness(brightness);
    }

    private void SetVolume(float volume)
    {
        PlayerPrefs.SetFloat("Volume", volume);
        if (volume == 0)
        {
            volume = 0.0001f;
        }
        else
        {
            volume /= 100;
        }
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
    }
}
