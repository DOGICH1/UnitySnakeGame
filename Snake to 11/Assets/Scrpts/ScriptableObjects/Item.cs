using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
[CreateAssetMenu(fileName = "Item")]
public class Item : ScriptableObject
{
    private PlayerStats _playerStats;
    public Sprite sprite;
    public string Name;
    public string Description;

    public float AddSpeed;
    public float AddSpeedPerPoint;
    public int AddDamage;
    public int AddMaxHealth;
    public int AddGrowth;

    public void Initialize(PlayerStats playerStats)
    {
        _playerStats = playerStats;
    }
    public void Select()
    {
        _playerStats.ChangeSpeed(AddSpeed);
        _playerStats.ChangeSpeedPerPoint(AddSpeedPerPoint);
        _playerStats.ChangeDamage(AddDamage);
        _playerStats.ChangeMaxHealth(AddMaxHealth);
        _playerStats.ChangeGrowth(AddGrowth);
    }

}
