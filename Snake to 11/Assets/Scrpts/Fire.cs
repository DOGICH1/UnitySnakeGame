using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] private BoxCollider2D _trigger;
    [SerializeField] private float _duration;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerController>(out PlayerController _playerController))
        {
            _playerController.SetOnFire();
        }
    }
    private void Update()
    {
        _duration -= Time.deltaTime;
        if  (_duration <= 0)
        {
            Destroy(gameObject);
        }
    }
}
