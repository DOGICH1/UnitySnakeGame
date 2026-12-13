using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.EventSystems.EventTrigger;

public class HeadMover : MonoBehaviour
{
    private Vector2 _targetDirection;
    private Vector2 _curentDirection;
    [SerializeField]private bool _canMove = true;
    private float _speed;
    private int _growth;
    private List<GameObject> _bodyList = new List<GameObject>();
    [SerializeField]private GameObject _bodyPrefab;
    [SerializeField] private int _startLenght;
    private Vector2 _newPos;
    private Vector2 _oldPos;

    [Header("Coliders")]
    [SerializeField] private Transform _coliderCentre;
    [SerializeField] private Transform _coliderRight;
    [SerializeField] private Transform _coliderLeft;

    [SerializeField] private float _coliderRadius;
    [SerializeField] private LayerMask _wallLayer;

    [Header("Components")]
    [SerializeField] private EventHandler _eventHandler;

    private bool _wallInFront;
    private bool _wallOnRight;
    private bool _wallOnLeft;

    

    public void SetDirection(Vector2 newDirection)
    {
        if (newDirection != -_targetDirection && _curentDirection == _targetDirection)
        {
            if (newDirection.x == 1) 
            {
                if (!((_wallOnRight && _curentDirection == Vector2.up) || (_wallOnLeft && _curentDirection == Vector2.down))) { _targetDirection = Vector2.right; }               
            }
            else if (newDirection.x == -1) 
            {
                if (!((_wallOnLeft && _curentDirection == Vector2.up) || (_wallOnRight && _curentDirection == Vector2.down))) { _targetDirection = Vector2.left; }               
            }
            else if (newDirection.y == 1) 
            {
                if (!((_wallOnLeft && _curentDirection == Vector2.right) || (_wallOnRight && _curentDirection == Vector2.left))) { _targetDirection = Vector2.up; }
            }
            else if (newDirection.y == -1) 
            {
                if (!((_wallOnRight && _curentDirection == Vector2.right) || (_wallOnLeft && _curentDirection == Vector2.left))) { _targetDirection = Vector2.down; }                
            }
        }  
    }

    private void Update()
    {
        Collider2D WallInFront = Physics2D.OverlapCircle(_coliderCentre.position, _coliderRadius, _wallLayer);
        if (WallInFront != null)
        {
            _wallInFront = true;
        }
        else
        {
            _wallInFront = false;
        }
        Collider2D WallOnRight = Physics2D.OverlapCircle(_coliderRight.position, _coliderRadius, _wallLayer);
        if (WallOnRight != null)
        {
            _wallOnRight = true;
        }
        else
        {
            _wallOnRight = false;
        }
        Collider2D WallOnLeft = Physics2D.OverlapCircle(_coliderLeft.position, _coliderRadius, _wallLayer);
        if (WallOnLeft != null)
        {
            _wallOnLeft = true;
        }
        else
        {
            _wallOnLeft = false;
        }
    }

    private void Start()
    {
        _targetDirection = Vector2.zero;
        _curentDirection = Vector2.zero;
        _bodyList.Add(gameObject);
        _addLenght(_startLenght);
    }
    public void StartMoving()
    {
        StartCoroutine(_snakeMove());
    }

    private IEnumerator _snakeMove()
    {
        while (_canMove)
        {
            yield return new WaitForSeconds(1/_speed);
            if (_targetDirection != Vector2.zero) { snakeMove(); }
        }
        yield return null;
    }

    public void _addLenght(int lenght)
    {
        for (int i = 0; i < lenght; i++)
        {
            GameObject newBody = Instantiate(_bodyPrefab, new Vector2(-100, -100), Quaternion.identity);
            _bodyList.Add(newBody);
        }
    }
    

    private void snakeMove()
    {
        Vector2 currentPos = transform.position;   
        if (_wallInFront && _targetDirection == _curentDirection) 
        {
            if (_wallOnLeft) { _targetDirection = _turn(_targetDirection , false);  }
            else { _targetDirection = _turn(_targetDirection, true); }
            crash();
        }
        _curentDirection = _targetDirection;
        for (int i = 0; i < _bodyList.Count; i++)
        {
            if (i == 0)
            {
                _newPos = currentPos + _targetDirection;
            }
            else if (i > 0)
            {
                _newPos = _oldPos;
            }
            _oldPos = _bodyList[i].transform.position;
            _bodyList[i].transform.position = _newPos;
        }
        if (_targetDirection == Vector2.up) { transform.rotation = Quaternion.Euler(0, 0, 0);}
        else if (_targetDirection == Vector2.left) { transform.rotation = Quaternion.Euler(0, 0, 90); }
        else if (_targetDirection == Vector2.down) { transform.rotation = Quaternion.Euler(0, 0, 180); }
        else if (_targetDirection == Vector2.right) { transform.rotation = Quaternion.Euler(0, 0, 270); }
    }

    private Vector2 _turn(Vector2 oldDirection, bool turnLeft)
    {
        Vector2 newDirection;
        newDirection.x = oldDirection.y;
        newDirection.y = oldDirection.x;
        if (_curentDirection.y != 0)
        {
            if (turnLeft)
            {
                return -newDirection;
            }
            else
            {
                return newDirection;
            }
        }
        else
        {
            if (!turnLeft)
            {
                return -newDirection;
            }
            else
            {
                return newDirection;
            }
        }
    }
    private void crash()
    {
        _eventHandler.InvokeBump();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("body"))
        {
            _eventHandler.InvokeEat();
        }
        else if (collision.gameObject.TryGetComponent<AppleManager>(out AppleManager apple))
        {
            apple._placeApple();
            _eventHandler.InvokeApple();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (_coliderCentre != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_coliderCentre.position, _coliderRadius);
        }       
    }

    public List<GameObject> GetBodyList()
    {
        return _bodyList;
    }
    public void SetSpeed(float speed)
    {
        _speed = speed;
    }
    public void StopSnake()
    {
        _canMove = false;
    }
    private void ResetSnake()
    {
        _canMove = true;
        for(int i = 1; i < _bodyList.Count; i++)
        {
            Destroy(_bodyList[i]);
        }
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        _bodyList.Clear();
        Start();
        StartMoving();
    }
    public void Death()
    {
        _canMove = false;
    }
    private void OnEnable()
    {
        _eventHandler.OnLevelEnd += StopSnake;
        _eventHandler.OnLevelRestart += ResetSnake;
    }
    private void OnDisable()
    {
        _eventHandler.OnLevelRestart -= ResetSnake;
        _eventHandler.OnLevelEnd -= StopSnake;
    }
    
}
