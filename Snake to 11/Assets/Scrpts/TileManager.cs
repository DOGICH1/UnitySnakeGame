using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    private List<Vector3> _allPos = new List<Vector3>();
    private List<Vector3> _busyPos = new List<Vector3>();
    private List<GameObject> _ocсupiedPos;
    [SerializeField] private HeadMover snake;

    private void Start()
    {
        _writeAllPos();
        _ocсupiedPos = snake.GetBodyList();
    }

    private void _writeAllPos()
    {
        _allPos.Clear();
        for (int x = -7; x <= 7; x++)
        {
            for (int y = -7; y <= 7; y++)
            {
                _allPos.Add(new Vector3(x, y, 0));
            }
        }
    }

    public List<Vector3> GetCleanPos()
    {
        _busyPos.Clear();
        foreach (GameObject obj in _ocсupiedPos)
        {
            _busyPos.Add(obj.transform.position);
        }

        return _allPos.Except(_busyPos).ToList();
    }
}
