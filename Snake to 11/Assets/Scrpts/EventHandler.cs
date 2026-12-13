using System;
using UnityEngine;

public class EventHandler : MonoBehaviour
{
    public event Action OnBump;
    public event Action OnEat;
    public event Action OnApple;
    public event Action OnLevelEnd;
    public event Action OnLevelRestart;

    public void InvokeBump()
    {
        OnBump?.Invoke();
    }
    public void InvokeEat()
    {
        OnEat?.Invoke();
    }
    public void InvokeApple()
    {
        OnApple?.Invoke();
    }
    public void InvokeLevelEnd()
    {
        OnLevelEnd?.Invoke();
    }
    public void InvokeLevelRestart()
    {
        OnLevelRestart?.Invoke();
    }
}
