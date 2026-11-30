using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Targeting")]
    private float _range;
    [SerializeField] private string _enemyTag = "Enemies";
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;
    private int _damage;
    private SpriteRenderer _spriteRenderer;
    private int _towerMaxHealth;
    private int _towerHealth;


    [Header("Tower Level Data")]
    [SerializeField] private TowerData _towerLevelData;
    private int _currentLevel = 1; 

    private Transform _target;

    private float _fireRate;

    private float _nextFireTime;
    private float _projectileSizeMultiplier = 1f;

    public float Damage { get { return _damage; } }
    public float Range { get { return _range; } }
    public float FireRate { get { return _fireRate; } }
    public float _TowerMaxHealth { get { return _towerMaxHealth; } }
    public float _TowerHealth { get { return _towerHealth; } }
    public int CurrentLevel { get { return _currentLevel; } set { _currentLevel = value; } }

    public TowerData TowerLevelData { get { return _towerLevelData; } }


    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyLevelStats();
    }
    private void FindTarget()
    {
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, _range);
        Transform nearestEnemey = null;
        float nearestDistance = Mathf.Infinity;

        foreach(Collider2D enemy in enemiesInRange)
        {
            if (enemy.CompareTag(_enemyTag))
            {
                float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
                if (distanceToEnemy < nearestDistance)
                {
                    nearestDistance = distanceToEnemy;
                    nearestEnemey = enemy.transform;
                }
            }
        }

        _target = nearestEnemey;
    }

    private void Shoot()
    {
        if (Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + 1f / _fireRate;
            if (_target != null)
            {
                Vector2 direction = (_target.position - _firePoint.position).normalized;
                GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, Quaternion.identity);
                Bullet1 bulletScript = bullet.GetComponent<Bullet1>();
                bulletScript.SetProjectileSize(_projectileSizeMultiplier);
                bulletScript.Shoot(direction);
            }
        }
    
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }

    

    public void ApplyLevelStats()
    {
        TowerLevelData temp;
        temp = _towerLevelData.TowerLevels[_currentLevel - 1];

        float damageBonus = 0f;
        float fireRateBonus = 0f;


        if (PlayerEquipment.Instance != null &&
            PlayerEquipment.Instance.EquippedMask != null)
        {
            damageBonus = PlayerEquipment.Instance.EquippedMask.DamagePercentage;
        }
      
        if (PlayerEquipment.Instance != null &&
            PlayerEquipment.Instance.EquippedMask != null)
        {
            fireRateBonus = PlayerEquipment.Instance.EquippedMask.FireRatePercentage;
        }
        float projectileSizeBonus = 0f;

        if (PlayerEquipment.Instance != null &&
            PlayerEquipment.Instance.EquippedMask != null)
        {
            projectileSizeBonus = PlayerEquipment.Instance.EquippedMask.ProjectileSizePercentage;
        }

        _projectileSizeMultiplier = 1f + projectileSizeBonus / 100f;
        _damage = Mathf.RoundToInt(temp.Damage * (1f + damageBonus / 100f));
        Debug.Log("Tower Damage with Mask Bonus: " + _damage);

        _towerHealth = temp.Health;
        _range = temp.Range;
        _fireRate = temp.FireRate * (1f + fireRateBonus / 100f);

        _spriteRenderer.sprite = temp.Sprite;
    }

    private void Update()
    {
        FindTarget();
        Shoot();
    }
}