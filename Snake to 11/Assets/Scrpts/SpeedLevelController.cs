using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeedLevelController : MonoBehaviour
{
    [SerializeField] private EventHandler _eventHandler;
    [SerializeField]private PlayerStats _playerStats;

    [SerializeField] private Animator _animator;

    [SerializeField]private PlayerStats _stats;
    [SerializeField] private LevelController _levelController;

    private int _points = 1;

    private void OnApple()
    {
        _points++;
        _animator.SetInteger("speed", _points);
        if (_points < 11)
        {
            _playerStats.ChangeSpeed(_stats.GetSpeedPerPoint(), true);
        }
        else if (_points == 11)
        {
            _levelController.StartTimer();
            _playerStats.ChangeSpeed((_stats.GetSpeedPerPoint() * 2), true);
        }
        else 
        {
            _playerStats.ChangeSpeed((_stats.GetSpeedPerPoint() * 2), true);
            _levelController.AddOverdrive();
        }
    }
    private void ResetSpeed()
    {
        _playerStats.ResetSpeedBoost();
        _points = 1;
        _animator.SetInteger("speed", _points);
    }

    private void OnEnable()
    {
        _eventHandler.OnApple += OnApple;
        _eventHandler.OnLevelEnd += ResetSpeed;
    }

    private void OnDisable()
    {
        _eventHandler.OnApple -= OnApple;
        _eventHandler.OnLevelEnd -= ResetSpeed;
    }

    
}
