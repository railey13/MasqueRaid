using UnityEngine;

public interface IProjectile
{
    void SetProjectileSize(float sizeMultiplier);
    void Shoot(Transform target);
}