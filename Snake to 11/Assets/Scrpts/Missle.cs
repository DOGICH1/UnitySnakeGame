using UnityEngine;

public class Missle : MonoBehaviour
{
    [SerializeField] private Transform _hit;
    [SerializeField] private float _coliderRadius;
    [SerializeField] private GameObject _fireBrefab;
    [SerializeField] private LayerMask _playerLayer;
    private HealthManager _healthManager;

    public void Initialize(HealthManager _health)
    {
        _healthManager = _health;
    }

    private void OnHit()
    {
        Collider2D hit = Physics2D.OverlapCircle(_hit.position, _coliderRadius, _playerLayer);
        if (hit != null && hit.CompareTag("Player"))
        {
            _healthManager._onHealthhanged(1);
        }
        Instantiate(_fireBrefab, transform.position, Quaternion.identity);
        Destroy(gameObject,0.1f);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_hit.position, _coliderRadius);
    }

}
