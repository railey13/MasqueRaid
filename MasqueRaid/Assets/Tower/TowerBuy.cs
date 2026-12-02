using System.Security.Cryptography;
using UnityEngine;

public class TowerBuy : MonoBehaviour {
    [SerializeField] private Transform _towerSpawnLocation;
    [SerializeField] private TowerData _tower1;
    [SerializeField] private TowerData _tower2;
    [SerializeField] private TowerData _tower3;

    public void BuildTower1() {
        BuildTower(_tower1);
    }

    public void BuildTower2() {
        BuildTower(_tower2);
    }

    public void BuildTower3() {
        BuildTower(_tower3);
    }

    private void BuildTower(TowerData tower) {
        if (Inventory.Instance.HasEnoughResources(tower.ConstructionCosts)) {
            Inventory.Instance.ConsumeResources(tower.ConstructionCosts);
            Instantiate(tower.TowerPrefab, _towerSpawnLocation.position, Quaternion.identity);
        }
    }
}
