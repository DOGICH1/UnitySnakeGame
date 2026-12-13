using UnityEngine;

[CreateAssetMenu(fileName ="Base Stats")]
public class BasePlayerStats : ScriptableObject
{
    public float Speed;
    public float SpeedPerPoint;
    public int Damage;
    public int MaxHealth;
    public int Growth;

}
