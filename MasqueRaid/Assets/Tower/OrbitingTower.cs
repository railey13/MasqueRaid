using UnityEngine;

public class OrbitingTower : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private int _bulletCount = 4;
    [SerializeField] private float _orbitRadius = 1.5f;
    [SerializeField] private float _spawnInterval = 5f;

    private float _spawnTimer;

    private void SpawnBullets()
    {
        for (int i = 0; i < _bulletCount; i++)
        {
            float angle = i * (360f / _bulletCount);

            GameObject bullet = Instantiate(
                _bulletPrefab,
                transform.position,
                Quaternion.identity
            );

            OrbitingBullet orbitingBullet = bullet.GetComponent<OrbitingBullet>();

            orbitingBullet.Initialize(transform, angle, _orbitRadius);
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
