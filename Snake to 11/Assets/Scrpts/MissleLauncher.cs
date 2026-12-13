
using UnityEngine;

public class MissleLauncher : MonoBehaviour
{
    [SerializeField] private GameObject _misslePrefab;
    [SerializeField] private HealthManager _healthManager;
    [SerializeField] private float _timeBetweenMissles;
    [SerializeField] private EventHandler _eventHandler;
    private GameObject missile;
    private bool _launching = false;
    private bool _stageNeededReached = false;
    private Vector3 _missilePosition;

    private float _missleTimer;
    void Start()
    {
        _missleTimer = _timeBetweenMissles;
    }

    private void LaunchMissle()
    {
        Vector3 _missilePosition = new Vector3(Random.Range(-7, 6) + 0.5f, Random.Range(-7, 6) + 0.5f, 0);
        missile = Instantiate(_misslePrefab, _missilePosition, Quaternion.identity);
        Missle _missleScript = missile.GetComponent<Missle>();
        _missleScript.Initialize(_healthManager);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (_missleTimer <= 0 && _launching && _stageNeededReached)
        {
            _missleTimer = _timeBetweenMissles;
            LaunchMissle();
        }
        else if (_launching && _stageNeededReached)
        {
            _missleTimer -= Time.deltaTime;
        }
    }
    private void _stop()
    {
        _launching = false;
        if (missile != null)
        {
            Destroy(missile);
        }
    }
    private void _startLaunching()
    {
        _launching = true;
    }
    public void StageReached()
    {
        _stageNeededReached = true;
    }

    private void OnEnable()
    {
        _eventHandler.OnLevelEnd += _stop;
        _eventHandler.OnLevelRestart += _startLaunching;
    }
    private void OnDisable()
    {
        _eventHandler.OnLevelEnd -= _stop;
        _eventHandler.OnLevelRestart -= _startLaunching;
    }
}
