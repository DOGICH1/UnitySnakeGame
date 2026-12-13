using UnityEngine;

public class Initializer : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] private HealthManager _healthManager;

    private void Start()
    {
        _playerStats.Initialize();
        _playerController.Initialize();
        _healthManager.Initialize();
    }
}
