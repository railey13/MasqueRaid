using UnityEngine;

public class Bullet1 : MonoBehaviour, IProjectile
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _lifespan = 3f;
    [SerializeField] private string _enemyTag = "Enemy";

    private Rigidbody2D rb;

    private  void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Shoot(Transform target)
    {
        Vector2 direction = ((Vector2)target.position - rb.position).normalized;

        rb.linearVelocity = direction * _speed;
        Destroy(gameObject, _lifespan);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(_enemyTag))
        {
            // Handle collision with enemy
            Debug.Log("Bullet hit an enemy!");
            Destroy(gameObject);
        }
    }
    public void SetProjectileSize(float sizeMultiplier)
    {
        transform.localScale *= sizeMultiplier;
    }



}
