using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]private BasePlayerStats _baseStats;
    [SerializeField] private TextMeshProUGUI _statsSummary;
    [SerializeField] private EventHandler _eventHandler;
    
    public event Action OnSpeedChanged;

    private float _baseSpeed;
    private float _baseSpeedPerPoint;
    private int _baseMaxHealth;
    private int _baseDamage;
    private int _baseGrowth;

    private float _addPlayerSpeed;
    private float _addSpeedPerPoint;
    private int _addMaxHealth;
    private int _addDamage;
    private int _addGrowth;

    private float _addSpeedBoost;

    public void Initialize()
    {
        _baseSpeed = _baseStats.Speed;
        _baseSpeedPerPoint = _baseStats.SpeedPerPoint;
        _baseMaxHealth = _baseStats.MaxHealth;
        _baseDamage = _baseStats.Damage;
        _baseGrowth = _baseStats.Growth;
        _updateText();
    }

    public void ChangeSpeed(float Change, bool boost =false)
    {
        if (boost)
        {
            _addSpeedBoost += Change;
        }
        else if (!boost)
        {
            _addPlayerSpeed += Change;
        }
        OnSpeedChanged?.Invoke();
        _updateText();
    }
    public void ResetSpeedBoost()
    {
        _addSpeedBoost = 0;
    }
    public void ChangeMaxHealth(int Change)
    {
        _addMaxHealth += Change;
        _updateText();
    }
    public void ChangeSpeedPerPoint(float Change)
    {
        _addSpeedPerPoint += Change;
        _updateText();
    }
    public void ChangeDamage(int Change)
    {
        _addDamage += Change;
        _updateText();
    }
    public void ChangeGrowth(int Change)
    {
        _addGrowth += Change;
        _updateText();
    }

    public float GetSpeed()
    {
        float result = _baseSpeed + _addPlayerSpeed + _addSpeedBoost;
        result = Mathf.Clamp(result, 1, 100);
        return result;
    }
    public float GetSpeedPerPoint()
    {
        float result = _baseSpeedPerPoint + _addSpeedPerPoint;
        result = Mathf.Clamp(result, 0.5f, 100);
        return result;
    }
    public int GetMaxHealth()
    {
        int result = _baseMaxHealth + _addMaxHealth;
        result = Mathf.Clamp(result, 1, 100);
        return result;

    }
    public int GetDamage()
    {
        int result = _baseDamage + _addDamage;
        result = Mathf.Clamp(result, 1, 100);
        return result;
    }
    public int GetGrowth()
    {
        int result = _baseGrowth + _addGrowth;
        result = Mathf.Clamp(result, 1, 100);
        return result;
    }
    private void _updateText()
    {
        _statsSummary.text = ($"" +
            $"Speed: {_baseSpeed + _addPlayerSpeed}\n" +
            $"Speed Gain: {_baseSpeedPerPoint + _addSpeedPerPoint}\n" +
            $"Max Health: {_baseMaxHealth + _addMaxHealth}\n" +
            $"Damage: {_baseDamage + _addDamage}\n" +
            $"Growth: {_baseGrowth + _addGrowth}");
    }
}

