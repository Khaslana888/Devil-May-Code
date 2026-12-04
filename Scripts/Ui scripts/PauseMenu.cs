using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float RunningTimeScale = 1f;

    [Header("Panels & Buttons")]
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _resumeButton;

    [Header("Audio")]
    [SerializeField] private AudioSource _musicSource;

    [Header("Shared Volume Controls")]
    [SerializeField] private RectTransform _volumeControlsContainer;
    [SerializeField] private RectTransform _settingsVolumeAnchor;
    [SerializeField] private RectTransform _pauseVolumeAnchor;

    private void Awake()
    {
        if (_musicSource != null)
        {
            _musicSource.ignoreListenerPause = true;
        }
    }

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(PauseGame);
        _resumeButton.onClick.AddListener(ResumeGame);
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(PauseGame);
        _resumeButton.onClick.RemoveListener(ResumeGame);
    }

    private void PauseGame()
    {
        Time.timeScale = PausedTimeScale;
        AudioListener.pause = true;

        if (_volumeControlsContainer != null && _pauseVolumeAnchor != null)
        {
            _volumeControlsContainer.SetParent(_pauseVolumeAnchor, false);
        }

        _pausePanel.SetActive(true);
    }

    private void ResumeGame()
    {
        _pausePanel.SetActive(false);

        if (_volumeControlsContainer != null && _settingsVolumeAnchor != null)
        {
            _volumeControlsContainer.SetParent(_settingsVolumeAnchor, false);
        }

        Time.timeScale = RunningTimeScale;
        AudioListener.pause = false;
    }
}
