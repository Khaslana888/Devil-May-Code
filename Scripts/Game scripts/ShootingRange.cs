using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShootingRange : MonoBehaviour
{
    private const float PercentMultiplier = 100f;
    private const float FullFillAmount = 1f;
    private const float EmptyFillAmount = 0f;

    [Header("Gameplay")]
    [SerializeField] private Shooter _shooter;
    [SerializeField] private TargetSpawner _targetSpawner;
    [SerializeField] private AmmoView _ammoView;
    [SerializeField] private float _roundDuration = 30f;
    [SerializeField] private int _pointsPerHit = 10;

    [Header("HUD")]
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private TMP_Text _scoreLabel;
    [SerializeField] private Image _timerFillImage;

    [Header("Results")]
    [SerializeField] private GameObject _resultsPanel;
    [SerializeField] private TMP_Text _finalScoreLabel;
    [SerializeField] private TMP_Text _accuracyLabel;
    [SerializeField] private Button _restartButton;

    private float _remainingTime;
    private int _scoreCount;
    private bool _isRoundActive;

    private void OnEnable()
    {
        _shooter.TargetHit += OnTargetHit;
        _shooter.AmmoChanged += _ammoView.UpdateAmmo;

        if (_restartButton != null)
        {
            _restartButton.onClick.AddListener(StartRound);
        }
    }

    private void OnDisable()
    {
        _shooter.TargetHit -= OnTargetHit;
        _shooter.AmmoChanged -= _ammoView.UpdateAmmo;

        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(StartRound);
        }
    }

    private void Update()
    {
        if (!_isRoundActive)
        {
            return;
        }

        _remainingTime -= Time.deltaTime;
        if (_remainingTime <= 0f)
        {
            _remainingTime = 0f;
            FinishRound();
            return;
        }

        _timerFillImage.fillAmount = _remainingTime / _roundDuration;
    }

    public void StartRound()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        _scoreCount = 0;
        _remainingTime = _roundDuration;
        _isRoundActive = true;

        UpdateScoreText();
        _timerFillImage.fillAmount = FullFillAmount;

        _resultsPanel.SetActive(false);
        _hudPanel.SetActive(true);

        _ammoView.SetMaxAmmo(_shooter.MaxAmmoCount);
        _shooter.PrepareForRound();
        _shooter.SetShootingActive(true);
        _targetSpawner.StartSpawning();
    }

    private void OnTargetHit(int hitCount)
    {
        _scoreCount = hitCount * _pointsPerHit;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        _scoreLabel.text = $"Очки: {_scoreCount}";
    }

    private void FinishRound()
    {
        _isRoundActive = false;
        _timerFillImage.fillAmount = EmptyFillAmount;

        _shooter.SetShootingActive(false);
        _targetSpawner.StopSpawning();

        _hudPanel.SetActive(false);
        _resultsPanel.SetActive(true);

        float accuracy = _shooter.ShotCount > 0
            ? ((float)_shooter.HitCount / _shooter.ShotCount) * PercentMultiplier
            : 0f;

        _finalScoreLabel.text = $"Очки: {_scoreCount}";
        _accuracyLabel.text = $"Точность: {accuracy:F0}%";
    }
}
