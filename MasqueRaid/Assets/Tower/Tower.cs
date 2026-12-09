using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour, ITakeDamage
{
    [Header("Targeting")]
    private float _range;
    [SerializeField] private TowerType _towerType;
    [SerializeField] private string _enemyTag = "Enemies";
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;
    private int _damage;
    private SpriteRenderer _spriteRenderer;
    private int _towerMaxHealth = 0;
    private int _towerHealth;


    [Header("Tower Level Data")]
    [SerializeField] private TowerData _towerLevelData;
    private int _currentLevel = 1; 

    private Transform _target;

    private float _fireRate;

    private float _nextFireTime;
    private float _projectileSizeMultiplier = 1f;

    private Dictionary<ResourceType, ResourceCost> _totalResourceConsumed = new Dictionary<ResourceType, ResourceCost>();

    public float Damage { get { return _damage; } }
    public float Range { get { return _range; } }
    public float FireRate { get { return _fireRate; } }
    public int MaxHealth { get { return _towerMaxHealth; } }
    public int Health { get { return _towerHealth; } }
    public int CurrentLevel { get { return _currentLevel; } set { _currentLevel = value; } }
    public TowerData TowerLevelData { get { return _towerLevelData; } }
    public Dictionary<ResourceType, ResourceCost> TotalResourceConsumed { get { return _totalResourceConsumed; } }


    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateTotalResourceConsumed(_towerLevelData.ConstructionCosts);
        ApplyLevelStats();
    }

    public void UpdateTotalResourceConsumed(ResourceCost[] costs) {
        foreach (ResourceCost cost in costs) {
            if (_totalResourceConsumed.ContainsKey(cost.ResourceMaterial._resourceType)) {
                _totalResourceConsumed[cost.ResourceMaterial._resourceType].ResourceAmount += cost.ResourceAmount;
            }
            else {
                _totalResourceConsumed.Add(cost.ResourceMaterial._resourceType, new ResourceCost(cost.ResourceMaterial, cost.ResourceAmount));
            }
        }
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
               
                GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, Quaternion.identity);
               

                IProjectile projectile = bullet.GetComponent<IProjectile>();

                projectile.SetProjectileSize(_projectileSizeMultiplier);
                projectile.Shoot(_target);
            }
        }
    
    }

    private void OnDrawGizmosSelected() {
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

        int oldMaxHealth = _towerMaxHealth;
        _towerMaxHealth = temp.Health;

        if (oldMaxHealth <= 0) { // when the tower is first created, set health to max health
            _towerHealth = _towerMaxHealth;
        }
        else { // keep the percentage of health after upgrading
            float healthPercentage = (float)_towerHealth / oldMaxHealth;
            _towerHealth = Mathf.RoundToInt(_towerMaxHealth * healthPercentage);
        }

        _range = temp.Range;
        _fireRate = temp.FireRate * (1f + fireRateBonus / 100f);

        _spriteRenderer.sprite = temp.Sprite;
    }

    public void RepairToMaxHealth() {
        _towerHealth = _towerMaxHealth;
    }

    public void TakeDamage(float damage) {
        _towerHealth -= Mathf.CeilToInt(damage);

        if (_towerHealth <= 0) {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        FindTarget();
        Shoot();
    }


}

public enum TowerType {
    Shoot,
    Field,
    Orbit
}