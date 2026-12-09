using UnityEngine;

[System.Serializable]
public class TowerLevelData
{
    [SerializeField] private int _damage;
    [SerializeField] private int _health;
    [SerializeField] private float _range;
    [SerializeField] private float _fireRate;
    [SerializeField] private ResourceCost[] _upgradeCosts;
    [SerializeField] private Sprite _sprite;


    [SerializeField] private int _bulletCount;
    [SerializeField] private float _orbitRadius;
    [SerializeField] private float _orbitSpeed;
    [SerializeField] private float _orbitDuration;
    [SerializeField] private float _releaseSpeed;
    [SerializeField] private float _spawnInterval;
    [SerializeField] private float _projectileSize;

    public int BulletCount => _bulletCount;
    public float OrbitRadius => _orbitRadius;
    public float OrbitSpeed => _orbitSpeed;
    public float OrbitDuration => _orbitDuration;
    public float ReleaseSpeed => _releaseSpeed;
    public float SpawnInterval => _spawnInterval;
    public float ProjectileSize => _projectileSize;

    public int Damage
    {
        get { return _damage; }
    }

    public int Health
    {
        get { return _health; }
    }

    public float Range
    {
        get { return _range; }
    }
    public float FireRate
    {
        get { return _fireRate; }
    }
    public ResourceCost[] UpgradeCosts
    {
        get { return _upgradeCosts; }
    }

    public Sprite Sprite
    {
        get { return _sprite; }
    }
}