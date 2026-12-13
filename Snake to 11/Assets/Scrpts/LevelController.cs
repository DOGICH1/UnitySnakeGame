using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class LevelController : MonoBehaviour
{
    [SerializeField] private float _timeNeeded;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private TextMeshProUGUI _OverdriveText;
    [SerializeField] private EventHandler _eventHandler;
    private float _time;
    private bool _startTimer;
    private bool _gameInProggres = true;
    private int _overDrive = 0;

    private void Start()
    {
        ResetTimer();
        _OverdriveText.text = "";
    }
    private void Update()
    {
        if (_startTimer && _time >= 0 && _gameInProggres)
        {
            _time -= Time.deltaTime;
            _timerText.text = (""+Math.Round(_time,2));
        }
        if (_time <= 0 && _gameInProggres)
        {
            _eventHandler.InvokeLevelEnd();
            _gameInProggres = false;
        }
    }
    public void AddOverdrive(int value = 1)
    {
        _overDrive += value;
        _OverdriveText.text = ("OVERDRIVE X"+_overDrive);
    }
    public void ResetTimer()
    {
        _time = _timeNeeded;
    }
    public void ResetLevel()
    {
        _overDrive = 0;
        _time = _timeNeeded;
        _gameInProggres = true;
        _startTimer = false;
        _OverdriveText.text = "";
        _timerText.text = "5.00";
    }
    public void StartTimer()
    {
        _startTimer = true;
    }
    private void OnEnable()
    {
        _eventHandler.OnApple += ResetTimer;
        _eventHandler.OnLevelRestart += ResetLevel;
    }
    private void OnDisable()
    {
        _eventHandler.OnLevelRestart -= ResetLevel;
        _eventHandler.OnApple -= ResetTimer;
    }

}
