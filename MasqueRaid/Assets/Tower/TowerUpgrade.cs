using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerUpgrade : MonoBehaviour {
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private TextMeshProUGUI _upgradeDetail;
    [SerializeField] private Button _upgradeButton;
    [SerializeField] private List<GameObject> _upgradeRequirements = new List<GameObject>();
    [SerializeField] private HealthBar _healthbar;

    private Tower _tower;

    public void UpdateUpgradeUI(Tower tower) {
        _tower = tower;

        foreach (GameObject row in _upgradeRequirements)
            row.SetActive(false);

        _upgradeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Upgrade";

        if (_tower == null) {
            _label.text = "";
            _upgradeDetail.text = "";
            return;
        }

        if (_tower.CurrentLevel >= _tower.TowerLevelData.TowerLevels.Length) {
            _label.text = "Max Level";
            _upgradeDetail.text = "";
            _upgradeButton.interactable = false;
            _upgradeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Max Level";
            return;
        }

        TowerLevelData currentLevelData = _tower.TowerLevelData.TowerLevels[_tower.CurrentLevel - 1];

        TowerLevelData nextLevelData = _tower.TowerLevelData.TowerLevels[_tower.CurrentLevel];

        _label.text = "Upgrade to Lvl. " + (_tower.CurrentLevel + 1);

        _upgradeDetail.text =
            $"Max HP: {currentLevelData.Health} -> {nextLevelData.Health}\n" +
            $"Damage: {currentLevelData.Damage} -> {nextLevelData.Damage}\n" +
            $"Range: {currentLevelData.Range} -> {nextLevelData.Range}\n" +
            $"Fire Rate: {currentLevelData.FireRate}/s -> {nextLevelData.FireRate}/s\n";

        ResourceCost[] cost = nextLevelData.UpgradeCosts;

        for (int i = 0; i < _upgradeRequirements.Count; i++) {
            GameObject obj = _upgradeRequirements[i];
            if (i < cost.Length) {
                obj.SetActive(true);
                ResourceCost resourceCost = cost[i];

                TextMeshProUGUI costText = obj.GetComponentInChildren<TextMeshProUGUI>();
                Image costImage = obj.GetComponentInChildren<Image>();

                if (costText != null) {
                    costText.text = resourceCost.ResourceAmount.ToString();
                }
                if (costImage != null) {
                    costImage.sprite = resourceCost.ResourceMaterial._sprite;
                }
            }
        }

        if (Inventory.Instance.HasEnoughResources(_tower.TowerLevelData.TowerLevels[_tower.CurrentLevel].UpgradeCosts)) {
            _upgradeButton.interactable = true;
        } 
        else {
            _upgradeButton.interactable = false;    
        }
    }

    public void UpgradeTower() {
        if (_tower.CurrentLevel >= _tower.TowerLevelData.TowerLevels.Length)
            return;

        TowerLevelData nextLevel = _tower.TowerLevelData.TowerLevels[_tower.CurrentLevel];

        if (Inventory.Instance.HasEnoughResources(nextLevel.UpgradeCosts)) {
            Debug.Log("Enough resources!");

            // Consume upgrade costs here
            foreach (ResourceCost cost in nextLevel.UpgradeCosts) {
                Inventory.Instance.ConsumeItem(
                    cost.ResourceMaterial,
                    cost.ResourceAmount
                );
            }

            _tower.UpdateTotalResourceConsumed(nextLevel.UpgradeCosts);

            _tower.CurrentLevel++;

            //Debug.Log("New Tower Level: " + CurrentLevel);

            _tower.ApplyLevelStats();
            _healthbar.Initialize(_tower.MaxHealth, _tower.Health);
        }
        else {
            Debug.Log("Not enough resources!");
        }
    }
}
