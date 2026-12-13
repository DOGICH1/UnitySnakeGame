using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private HeadMover _headMover;
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] private Image _fireHud;

    [SerializeField] private Vector2 _moveDirection;
    [SerializeField] private float _fireDuration;
    private float _fireTimer;

    [SerializeField] private InputActionReference _move;
    [SerializeField] private EventHandler _eventHandler;
    private int _fire = 0;
    private bool _onFire;

    public void Initialize()
    {
        _headMover.SetSpeed(_playerStats.GetSpeed());
        _headMover.StartMoving();
    }

    private void Update()
    {
        _moveDirection = _move.action.ReadValue<Vector2>();
        _headMover.SetDirection(_moveDirection);
        if (_onFire && _fireTimer > 0)
        {
            _fireTimer -= Time.deltaTime;
        }
        else if (_onFire && _fireTimer <= 0)
        {
            _onFire = false;
            _fire = 0;
            _fireHud.color = new Color(_fireHud.color.r, _fireHud.color.g, _fireHud.color.b, 0f);
            _setSpeed();
        }
    }
    private void OnEnable()
    {
        _playerStats.OnSpeedChanged += _setSpeed;
        _eventHandler.OnApple += _grow;
    }
    private void OnDisable()
    {
        _eventHandler.OnApple -= _grow;
        _playerStats.OnSpeedChanged -= _setSpeed;
    }
    private void _setSpeed()
    {
        if (_fire <= 0)
        {
            _headMover.SetSpeed(_playerStats.GetSpeed());
        }
        else if (_fire >= 1)
        {
            _headMover.SetSpeed(_playerStats.GetSpeed()*(_fire*2));
        }
        
    }
    private void _grow()
    {
        _headMover._addLenght(_playerStats.GetGrowth());
    }
    public void SetOnFire()
    {
        _fireTimer = _fireDuration;
        _onFire = true;
        _fire++;
        _setSpeed();
        _fireHud.color = new Color(_fireHud.color.r, _fireHud.color.g, _fireHud.color.b, Mathf.Clamp((_fire * 0.15f),0,0.8f));
        Debug.Log(_fire * 0.15f);
    }
}
