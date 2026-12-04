using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Shooter : MonoBehaviour
{
    private const int LeftMouseButton = 0;
    private const float MaxRayDistance = 200f;
    private const float DefaultPitch = 1f;

    [Header("References")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private TMP_Text _reloadLabel;
    [SerializeField] private Button _reloadButton;

    [Header("Weapon Settings")]
    [SerializeField] private int _maxAmmoCount = 6;
    [SerializeField] private float _reloadDuration = 1f;
    [SerializeField] private KeyCode _reloadKey = KeyCode.R;

    [Header("Audio")]
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioClip[] _hitClips;
    [SerializeField] private AudioClip _missClip;
    [SerializeField] private AudioClip _reloadClip;
    [SerializeField] private float _minHitPitch = 0.9f;
    [SerializeField] private float _maxHitPitch = 1.1f;

    private int _currentAmmoCount;
    private int _shotCount;
    private int _hitCount;
    private bool _isCanShoot;
    private Coroutine _reloadRoutine;
    private WaitForSeconds _reloadDelay;

    public event Action<int> AmmoChanged;
    public event Action<int> TargetHit;

    public int MaxAmmoCount => _maxAmmoCount;
    public int ShotCount => _shotCount;
    public int HitCount => _hitCount;

    private void Awake()
    {
        _reloadDelay = new WaitForSeconds(_reloadDuration);

        if (_reloadLabel != null)
        {
            _reloadLabel.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (_reloadButton != null)
        {
            _reloadButton.onClick.AddListener(StartReload);
        }
    }

    private void OnDisable()
    {
        if (_reloadButton != null)
        {
            _reloadButton.onClick.RemoveListener(StartReload);
        }

        StopReloadRoutine();
    }

    private void Update()
    {
        if (!_isCanShoot || Time.timeScale == 0f)
        {
            return;
        }

        if (Input.GetKeyDown(_reloadKey))
        {
            StartReload();
        }

        if (Input.GetMouseButtonDown(LeftMouseButton))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            TryShoot();
        }
    }

    public void PrepareForRound()
    {
        StopReloadRoutine();
        _shotCount = 0;
        _hitCount = 0;
        _currentAmmoCount = _maxAmmoCount;
        AmmoChanged?.Invoke(_currentAmmoCount);
    }

    public void SetShootingActive(bool isActive)
    {
        _isCanShoot = isActive;
    }

    public void StartReload()
    {
        if (!_isCanShoot || Time.timeScale == 0f)
        {
            return;
        }

        if (_reloadRoutine != null || _currentAmmoCount == _maxAmmoCount)
        {
            return;
        }

        _reloadRoutine = StartCoroutine(Reload());
    }

    private void TryShoot()
    {
        if (_reloadRoutine != null || _currentAmmoCount <= 0)
        {
            return;
        }

        _currentAmmoCount--;
        _shotCount++;
        AmmoChanged?.Invoke(_currentAmmoCount);

        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, MaxRayDistance, _targetLayer))
        {
            if (hitInfo.collider.TryGetComponent(out Target target))
            {
                _hitCount++;
                PlayHitSound();
                target.TakeHit();
                TargetHit?.Invoke(_hitCount);
                return;
            }
        }

        PlayMissSound();
    }

    private IEnumerator Reload()
    {
        if (_reloadLabel != null)
        {
            _reloadLabel.gameObject.SetActive(true);
        }

        if (_sfxSource != null && _reloadClip != null)
        {
            _sfxSource.pitch = DefaultPitch;
            _sfxSource.PlayOneShot(_reloadClip);
        }

        yield return _reloadDelay;

        _currentAmmoCount = _maxAmmoCount;
        AmmoChanged?.Invoke(_currentAmmoCount);

        if (_reloadLabel != null)
        {
            _reloadLabel.gameObject.SetActive(false);
        }

        _reloadRoutine = null;
    }

    private void StopReloadRoutine()
    {
        if (_reloadRoutine != null)
        {
            StopCoroutine(_reloadRoutine);
            _reloadRoutine = null;
        }

        if (_reloadLabel != null)
        {
            _reloadLabel.gameObject.SetActive(false);
        }
    }

    private void PlayHitSound()
    {
        if (_sfxSource == null || _hitClips == null || _hitClips.Length == 0)
        {
            return;
        }

        int clipIndex = UnityEngine.Random.Range(0, _hitClips.Length);
        _sfxSource.pitch = UnityEngine.Random.Range(_minHitPitch, _maxHitPitch);
        _sfxSource.PlayOneShot(_hitClips[clipIndex]);
    }

    private void PlayMissSound()
    {
        if (_sfxSource != null && _missClip != null)
        {
            _sfxSource.pitch = DefaultPitch;
            _sfxSource.PlayOneShot(_missClip);
        }
    }
}
