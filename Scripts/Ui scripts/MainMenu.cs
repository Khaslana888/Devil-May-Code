using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private ShootingRange _shootingRange;
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _aboutPanel;
    [SerializeField] private GameObject _hudPanel;

    [Header("Buttons")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _aboutButton;
    [SerializeField] private Button _settingsBackButton;
    [SerializeField] private Button _aboutBackButton;

    private void Start()
    {
        ShowMainMenu();
    }

    private void OnEnable()
    {
        _playButton.onClick.AddListener(StartGame);
        _settingsButton.onClick.AddListener(ShowSettings);
        _aboutButton.onClick.AddListener(ShowAbout);
        _settingsBackButton.onClick.AddListener(ShowMainMenu);
        _aboutBackButton.onClick.AddListener(ShowMainMenu);
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(StartGame);
        _settingsButton.onClick.RemoveListener(ShowSettings);
        _aboutButton.onClick.RemoveListener(ShowAbout);
        _settingsBackButton.onClick.RemoveListener(ShowMainMenu);
        _aboutBackButton.onClick.RemoveListener(ShowMainMenu);
    }

    private void StartGame()
    {
        _mainMenuPanel.SetActive(false);
        if (_hudPanel != null)
        {
            _hudPanel.SetActive(true);
        }
        _shootingRange.StartRound();

    }

    private void ShowSettings()
    {
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(true);
    }

    private void ShowAbout()
    {
        _mainMenuPanel.SetActive(false);
        _aboutPanel.SetActive(true);
    }

    private void ShowMainMenu()
    {
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
    }
}
