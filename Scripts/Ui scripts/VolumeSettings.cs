using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    private const string MusicVolumeParameter = "MusicVol";
    private const string SfxVolumeParameter = "SFXVol";
    private const float MinSliderValue = 0.0001f;
    private const float MaxSliderValue = 1f;
    private const float MutedDecibels = -80f;
    private const float DecibelMultiplier = 20f;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer _audioMixer;

    [Header("UI Controls")]
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _muteToggle;

    [Header("Default Values")]
    [SerializeField] private float _defaultVolume = 0.75f;

    private float _savedMusicVolume;
    private float _savedSfxVolume;

    private void Awake()
    {
        _savedMusicVolume = _defaultVolume;
        _savedSfxVolume = _defaultVolume;
        _musicSlider.value = _defaultVolume;
        _sfxSlider.value = _defaultVolume;
    }

    private void Start()
    {
        ApplyMusicVolume(_musicSlider.value);
        ApplySfxVolume(_sfxSlider.value);
    }

    private void OnEnable()
    {
        _musicSlider.onValueChanged.AddListener(ApplyMusicVolume);
        _sfxSlider.onValueChanged.AddListener(ApplySfxVolume);
        _muteToggle.onValueChanged.AddListener(ToggleMute);
    }

    private void OnDisable()
    {
        _musicSlider.onValueChanged.RemoveListener(ApplyMusicVolume);
        _sfxSlider.onValueChanged.RemoveListener(ApplySfxVolume);
        _muteToggle.onValueChanged.RemoveListener(ToggleMute);
    }

    private void ApplyMusicVolume(float sliderValue)
    {
        _savedMusicVolume = sliderValue;
        if (!_muteToggle.isOn)
        {
            _audioMixer.SetFloat(MusicVolumeParameter, ConvertToDecibels(sliderValue));
        }
    }

    private void ApplySfxVolume(float sliderValue)
    {
        _savedSfxVolume = sliderValue;
        if (!_muteToggle.isOn)
        {
            _audioMixer.SetFloat(SfxVolumeParameter, ConvertToDecibels(sliderValue));
        }
    }

    private void ToggleMute(bool isMuted)
    {
        if (isMuted)
        {
            _audioMixer.SetFloat(MusicVolumeParameter, MutedDecibels);
            _audioMixer.SetFloat(SfxVolumeParameter, MutedDecibels);
        }
        else
        {
            ApplyMusicVolume(_savedMusicVolume);
            ApplySfxVolume(_savedSfxVolume);
        }
    }

    private float ConvertToDecibels(float linearValue)
    {
        float clampedValue = Mathf.Clamp(linearValue, MinSliderValue, MaxSliderValue);
        return Mathf.Log10(clampedValue) * DecibelMultiplier;
    }
}
