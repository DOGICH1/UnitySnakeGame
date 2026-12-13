using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class HealthManager : MonoBehaviour
{
    [SerializeField]private HeadMover _playerSnake;
    [SerializeField] private Image _healthBar;

    [SerializeField] private float _changeRate;
    [SerializeField] private EventHandler _eventHandler;
    [SerializeField] private GameObject _deathScreen;
    private float _fillAmout;
    private float _targetFillAmout;

    private int _health;

    [SerializeField] private PlayerStats _playerStats;

    public void Initialize()
    {
        _health = _playerStats.GetMaxHealth();
        _targetFillAmout = (float)_health / _playerStats.GetMaxHealth();
    }

    public void _onHealthhanged(int damage)
    {
        _health -= damage;
        if (_healthBar != null)
        {
            _targetFillAmout = ((float)_health / _playerStats.GetMaxHealth());
        }
        else { Debug.Log("There's no HP bar!"); }

        if (_health <= 0)
        {
            _deathScreen.SetActive(true);
            _playerSnake.Death();
        }
    }
    private void _dealDamage()
    {
        _onHealthhanged(_playerStats.GetDamage());
    }

    private void OnEnable()
    {
        _eventHandler.OnBump += _dealDamage;
        _eventHandler.OnEat += _dealDamage;
        _eventHandler.OnLevelRestart += Initialize;
    }
    private void OnDisable()
    {
        _eventHandler.OnBump -= _dealDamage;
        _eventHandler.OnEat -= _dealDamage;
        _eventHandler.OnLevelRestart -= Initialize;
    }
    private void Update()
    {
        _healthBar.fillAmount = Mathf.Lerp(_healthBar.fillAmount, _targetFillAmout, _changeRate);
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
