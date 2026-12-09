
using System.Collections.Generic;
using UnityEngine;

public abstract class TowerBase : MonoBehaviour, ITakeDamage
{
    [Header("Tower Level Data")]
    [SerializeField] protected TowerData _towerLevelData;

    protected int _currentLevel = 1;
    protected int _towerMaxHealth;
    protected int _towerHealth;

    protected Dictionary<ResourceType, ResourceCost> _totalResourceConsumed =
        new Dictionary<ResourceType, ResourceCost>();

    public int MaxHealth => _towerMaxHealth;
    public int Health => _towerHealth;

    public int CurrentLevel
    {
        get { return _currentLevel; }
        set { _currentLevel = value; }
    }

    public TowerData TowerLevelData => _towerLevelData;

    public Dictionary<ResourceType, ResourceCost> TotalResourceConsumed =>
        _totalResourceConsumed;

    protected virtual void Start()
    {
        UpdateTotalResourceConsumed(_towerLevelData.ConstructionCosts);
        ApplyLevelStats();
    }

    public void UpdateTotalResourceConsumed(ResourceCost[] costs)
    {
        foreach (ResourceCost cost in costs)
        {
            if (_totalResourceConsumed.ContainsKey(cost.ResourceMaterial._resourceType))
            {
                _totalResourceConsumed[cost.ResourceMaterial._resourceType].ResourceAmount
                    += cost.ResourceAmount;
            }
            else
            {
                _totalResourceConsumed.Add(
                    cost.ResourceMaterial._resourceType,
                    new ResourceCost(cost.ResourceMaterial, cost.ResourceAmount)
                );
            }
        }
    }

    protected void SetMaxHealth(int newMaxHealth)
    {
        int oldMaxHealth = _towerMaxHealth;
        _towerMaxHealth = newMaxHealth;

        if (oldMaxHealth <= 0)
        {
            _towerHealth = _towerMaxHealth;
        }
        else
        {
            float healthPercentage = (float)_towerHealth / oldMaxHealth;
            _towerHealth = Mathf.RoundToInt(_towerMaxHealth * healthPercentage);
        }
    }

    public void RepairToMaxHealth()
    {
        _towerHealth = _towerMaxHealth;
    }

    public virtual void TakeDamage(float damage)
    {
        _towerHealth -= Mathf.CeilToInt(damage);

        if (_towerHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    public abstract void ApplyLevelStats();

    public virtual float Damage => 0f;
    public virtual float Range => 0f;
    public virtual float FireRate => 0f;
}
