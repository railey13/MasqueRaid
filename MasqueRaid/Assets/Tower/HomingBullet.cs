using UnityEngine;

public class HomingBullet : MonoBehaviour, IProjectile
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _lifespan = 3f;
    [SerializeField] private float _turnSpeed = 5f;
    [SerializeField] private string _enemyTag = "Enemies";

    private Transform _target;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Shoot(Transform target)
    {
        _target = target;
        Destroy(gameObject, _lifespan);
    }

    public void SetProjectileSize(float sizeMultiplier)
    {
        transform.localScale *= sizeMultiplier;
    }

    private void FixedUpdate()
    {
        if (_target == null)
        {
            //Destroy(gameObject);
            return;
        }

        Vector2 direction = ((Vector2)_target.position - _rb.position).normalized;

        Vector2 currentVelocity = _rb.linearVelocity;
        Vector2 targetVelocity = direction * _speed;

        _rb.linearVelocity = Vector2.MoveTowards(
            currentVelocity,
            targetVelocity,
            _turnSpeed * Time.fixedDeltaTime
        );
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(_enemyTag))
        {
            Debug.Log("Homing bullet hit an enemy!");
            Destroy(gameObject);
        }
    }
}