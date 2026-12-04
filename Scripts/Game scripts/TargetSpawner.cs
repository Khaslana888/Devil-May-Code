using System.Collections;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    private const float HalfMultiplier = 0.5f;

    [Header("Spawn Settings")]
    [SerializeField] private Target _targetPrefab;
    [SerializeField] private Vector3 _zoneSize = new Vector3(10f, 4f, 2f);
    [SerializeField] private int _targetCount = 3;
    [SerializeField] private float _respawnDuration = 1f;

    private Target[] _targets;
    private Coroutine[] _respawnRoutines;
    private WaitForSeconds _respawnDelay;

    private void Awake()
    {
        _targets = new Target[_targetCount];
        _respawnRoutines = new Coroutine[_targetCount];
        _respawnDelay = new WaitForSeconds(_respawnDuration);

        for (int targetIndex = 0; targetIndex < _targetCount; targetIndex++)
        {
            Target target = Instantiate(_targetPrefab, GetRandomPoint(), Quaternion.identity, transform);
            target.gameObject.SetActive(false);
            _targets[targetIndex] = target;
        }
    }

    private void OnEnable()
    {
        for (int targetIndex = 0; targetIndex < _targets.Length; targetIndex++)
        {
            _targets[targetIndex].Hit += OnTargetHit;
        }
    }

    private void OnDisable()
    {
        for (int targetIndex = 0; targetIndex < _targets.Length; targetIndex++)
        {
            if (_targets[targetIndex] != null)
            {
                _targets[targetIndex].Hit -= OnTargetHit;
            }
        }

        StopAllRespawns();
    }

    public void StartSpawning()
    {
        StopAllRespawns();

        for (int targetIndex = 0; targetIndex < _targets.Length; targetIndex++)
        {
            _targets[targetIndex].transform.position = GetRandomPoint();
            _targets[targetIndex].gameObject.SetActive(true);
        }
    }

    public void StopSpawning()
    {
        StopAllRespawns();

        for (int targetIndex = 0; targetIndex < _targets.Length; targetIndex++)
        {
            _targets[targetIndex].gameObject.SetActive(false);
        }
    }

    private void OnTargetHit(Target hitTarget)
    {
        for (int targetIndex = 0; targetIndex < _targets.Length; targetIndex++)
        {
            if (_targets[targetIndex] == hitTarget)
            {
                if (_respawnRoutines[targetIndex] != null)
                {
                    StopCoroutine(_respawnRoutines[targetIndex]);
                }

                _respawnRoutines[targetIndex] = StartCoroutine(RespawnTarget(targetIndex));
                break;
            }
        }
    }

    private IEnumerator RespawnTarget(int targetIndex)
    {
        yield return _respawnDelay;

        _targets[targetIndex].transform.position = GetRandomPoint();
        _targets[targetIndex].gameObject.SetActive(true);
        _respawnRoutines[targetIndex] = null;
    }

    private void StopAllRespawns()
    {
        for (int targetIndex = 0; targetIndex < _respawnRoutines.Length; targetIndex++)
        {
            if (_respawnRoutines[targetIndex] != null)
            {
                StopCoroutine(_respawnRoutines[targetIndex]);
                _respawnRoutines[targetIndex] = null;
            }
        }
    }

    private Vector3 GetRandomPoint()
    {
        Vector3 halfSize = _zoneSize * HalfMultiplier;
        float randomX = Random.Range(-halfSize.x, halfSize.x);
        float randomY = Random.Range(-halfSize.y, halfSize.y);
        float randomZ = Random.Range(-halfSize.z, halfSize.z);
        return transform.position + new Vector3(randomX, randomY, randomZ);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, _zoneSize);
    }
}
