
using UnityEngine;

public class OrbitingBullet : MonoBehaviour
{
    [Header("Orbit Settings")]
    [SerializeField] private float _orbitRadius = 1.5f;
    [SerializeField] private float _orbitSpeed = 180f;
    [SerializeField] private float _orbitDuration = 3f;

    [Header("Release Settings")]
    [SerializeField] private float _releaseSpeed = 5f;
    [SerializeField] private float _lifespan = 10f;

    [Header("Collision Settings")]
    [SerializeField] private string _enemyTag = "Enemy";
    [SerializeField] private float _damage = 10f;

    private Transform _tower;
    private float _currentAngle;
    private float _orbitTimer;
    private bool _released;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(
        Transform tower,
        float startingAngle,
        float orbitRadius,
        float orbitSpeed,
        float orbitDuration,
        float releaseSpeed)
    {
        _tower = tower;
        _currentAngle = startingAngle;

        _orbitRadius = orbitRadius;
        _orbitSpeed = orbitSpeed;
        _orbitDuration = orbitDuration;
        _releaseSpeed = releaseSpeed;

        Vector2 offset = new Vector2(
            Mathf.Cos(_currentAngle * Mathf.Deg2Rad),
            Mathf.Sin(_currentAngle * Mathf.Deg2Rad)
        ) * _orbitRadius;

        transform.position = (Vector2)_tower.position + offset;

        Destroy(gameObject, _lifespan);
    }

    private void Update()
    {
        if (_tower == null)
        {
            Destroy(gameObject);
            return;
        }

        if (!_released)
        {
            _orbitTimer += Time.deltaTime;

            _currentAngle += _orbitSpeed * Time.deltaTime;

            Vector2 offset = new Vector2(
                Mathf.Cos(_currentAngle * Mathf.Deg2Rad),
                Mathf.Sin(_currentAngle * Mathf.Deg2Rad)
            ) * _orbitRadius;

            transform.position = (Vector2)_tower.position + offset;

            if (_orbitTimer >= _orbitDuration)
            {
                _released = true;

                Vector2 releaseDirection =
                    ((Vector2)transform.position -
                    (Vector2)_tower.position).normalized;

                _rb.linearVelocity = releaseDirection * _releaseSpeed;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(_enemyTag))
        {
            EnemyHealthController enemyHealth =
                other.GetComponent<EnemyHealthController>();

            if (enemyHealth != null)
            {
                enemyHealth.enemyTakesDamage(_damage);

                Debug.Log("Orbiting bullet dealt " + _damage + " damage!");
            }

            Destroy(gameObject);
        }
    }
}
