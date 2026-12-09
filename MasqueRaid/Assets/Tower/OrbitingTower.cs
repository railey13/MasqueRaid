
using UnityEngine;

public class OrbitingTower : TowerBase
{
    [Header("Orbiting Bullet Settings")]
    [SerializeField] private GameObject _bulletPrefab;

    private int _bulletCount;
    private float _orbitRadius;
    private float _orbitSpeed;
    private float _orbitDuration;
    private float _releaseSpeed;
    private float _spawnInterval;

    private float _projectileSizeMultiplier = 1f;
    private float _spawnTimer;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public override void ApplyLevelStats()
    {
        TowerLevelData temp =
            _towerLevelData.TowerLevels[_currentLevel - 1];

        // Apply health
        SetMaxHealth(temp.Health);

        // Apply orbiting tower stats
        _bulletCount = temp.BulletCount;
        _orbitRadius = temp.OrbitRadius;
        _orbitSpeed = temp.OrbitSpeed;
        _orbitDuration = temp.OrbitDuration;
        _releaseSpeed = temp.ReleaseSpeed;
        _spawnInterval = temp.SpawnInterval;

        _bulletCount = temp.BulletCount;
        _orbitRadius = temp.OrbitRadius;
        _orbitSpeed = temp.OrbitSpeed;
        _orbitDuration = temp.OrbitDuration;
        _releaseSpeed = temp.ReleaseSpeed;
        _spawnInterval = temp.SpawnInterval;

        Debug.Log(
    $"Orbit Tower Stats: Bullets={_bulletCount}, " +
    $"Spawn Interval={_spawnInterval}"

);

        // Apply projectile size bonus from equipped mask
        float projectileSizeBonus = 0f;

        if (PlayerEquipment.Instance != null &&
            PlayerEquipment.Instance.EquippedMask != null)
        {
            projectileSizeBonus =
                PlayerEquipment.Instance.EquippedMask.ProjectileSizePercentage;
        }

        _projectileSizeMultiplier =
            (1f + projectileSizeBonus / 100f) * temp.ProjectileSize;

        if (_spriteRenderer != null)
        {
            _spriteRenderer.sprite = temp.Sprite;
        }
    }

    private void SpawnBullets()
    {
        Debug.Log("Orbit Tower is spawning bullets!");
        for (int i = 0; i < _bulletCount; i++)
        {
            float angle = i * (360f / _bulletCount);

            GameObject bullet = Instantiate(
                _bulletPrefab,
                transform.position,
                Quaternion.identity
            );

            bullet.transform.localScale *= _projectileSizeMultiplier;

            OrbitingBullet orbitingBullet =
                bullet.GetComponent<OrbitingBullet>();

            orbitingBullet.Initialize(
                transform,
                angle,
                _orbitRadius,
                _orbitSpeed,
                _orbitDuration,
                _releaseSpeed
            );
        }
    }

    private void Update()
    {
        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0f;
            SpawnBullets();
        }
    }
}
