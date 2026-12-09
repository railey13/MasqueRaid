
using UnityEngine;

public class Tower : TowerBase
{
    [Header("Targeting")]
    [SerializeField] private TowerType _towerType;
    [SerializeField] private string _enemyTag = "Enemies";
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;

    private float _range;
    private int _damage;
    private SpriteRenderer _spriteRenderer;

    private Transform _target;
    private float _fireRate;
    private float _nextFireTime;
    private float _projectileSizeMultiplier = 1f;

    public override float Damage => _damage;
    public override float Range => _range;
    public override float FireRate => _fireRate;

    protected override void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        base.Start();
    }

    private void FindTarget()
    {
        Collider2D[] enemiesInRange =
            Physics2D.OverlapCircleAll(transform.position, _range);

        Transform nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemiesInRange)
        {
            if (enemy.CompareTag(_enemyTag))
            {
                float distanceToEnemy =
                    Vector2.Distance(transform.position, enemy.transform.position);

                if (distanceToEnemy < nearestDistance)
                {
                    nearestDistance = distanceToEnemy;
                    nearestEnemy = enemy.transform;
                }
            }
        }

        _target = nearestEnemy;
    }

    private void Shoot()
    {
        if (Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + 1f / _fireRate;

            if (_target != null)
            {
                GameObject bullet = Instantiate(
                    _bulletPrefab,
                    _firePoint.position,
                    Quaternion.identity
                );

                IProjectile projectile = bullet.GetComponent<IProjectile>();

                projectile.SetProjectileSize(_projectileSizeMultiplier);
                projectile.Shoot(_target);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }

    public override void ApplyLevelStats()
    {
        TowerLevelData temp =
            _towerLevelData.TowerLevels[_currentLevel - 1];

        float damageBonus = 0f;
        float fireRateBonus = 0f;
        float projectileSizeBonus = 0f;

        if (PlayerEquipment.Instance != null &&
            PlayerEquipment.Instance.EquippedMask != null)
        {
            damageBonus =
                PlayerEquipment.Instance.EquippedMask.DamagePercentage;

            fireRateBonus =
                PlayerEquipment.Instance.EquippedMask.FireRatePercentage;

            projectileSizeBonus =
                PlayerEquipment.Instance.EquippedMask.ProjectileSizePercentage;
        }

        _projectileSizeMultiplier =
            1f + projectileSizeBonus / 100f;

        _damage = Mathf.RoundToInt(
            temp.Damage * (1f + damageBonus / 100f)
        );

        SetMaxHealth(temp.Health);

        _range = temp.Range;

        _fireRate =
            temp.FireRate * (1f + fireRateBonus / 100f);

        if (_spriteRenderer != null)
        {
            _spriteRenderer.sprite = temp.Sprite;
        }
    }

    private void Update()
    {
        FindTarget();
        Shoot();
    }
}

public enum TowerType
{
    Shoot,
    Field,
    Orbit
}
