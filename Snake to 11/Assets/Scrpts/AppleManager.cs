using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AppleManager : MonoBehaviour
{
    private TileManager _tileManager;
    [SerializeField]private EventHandler _eventHandler;

    private List<Vector3> _applePossiblePos;

    private void Start()
    {
        _tileManager = FindAnyObjectByType<TileManager>();
    }

    public void _placeApple()
    {
        _applePossiblePos = _tileManager.GetCleanPos();
        int index = Random.Range(0, _applePossiblePos.Count);
        transform.position = _applePossiblePos[index];
    }
    private void ResetApple()
    {
        transform.position = new Vector3(0, 3, 0);
    }
    private void OnEnable()
    {
        _eventHandler.OnLevelRestart += ResetApple;
    }
    private void OnDisable()
    {
        _eventHandler.OnLevelRestart -= ResetApple;
    }

}
