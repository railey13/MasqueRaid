using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerRepair : MonoBehaviour {
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private TextMeshProUGUI _repairDetail;
    [SerializeField] private Button _repairButton;
    [SerializeField] private List<GameObject> _repairRequirements = new List<GameObject>();
    [SerializeField] private HealthBar _healthbar;

    private Tower _tower;
    private List<ResourceCost> _repairCost = new List<ResourceCost>();

    public void UpdateRepairGUI(Tower tower) {
        _tower = tower;

        foreach (GameObject row in _repairRequirements)
            row.SetActive(false);

        if (_tower == null) {
            _repairDetail.text = "";
            return;
        }

        TowerLevelData currentLevelData = _tower.TowerLevelData.TowerLevels[_tower.CurrentLevel - 1];

        _repairDetail.text =
            $"HP: {_tower.Health} -> {currentLevelData.Health}\n" +
            $"Damage: {_tower.Damage}\n" +
            $"Range: {_tower.Range} -> {currentLevelData.Range}\n" +
            $"Fire Rate: {_tower.FireRate} -> {currentLevelData.FireRate}\n";

        if (!DetermineRepairCost()) {
            _repairButton.interactable = false;
            return;
        }
        else {
            _repairButton.interactable = true;
        }
        

        for (int i = 0; i < _repairRequirements.Count; i++) {
            GameObject obj = _repairRequirements[i];
            if (i < _repairCost.Count) {
                obj.SetActive(true);
                ResourceCost resourceCost = _repairCost[i];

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
    }

    public bool DetermineRepairCost() {
        _repairCost.Clear();

        TowerLevelData currentLevelData = _tower.TowerLevelData.TowerLevels[_tower.CurrentLevel - 1];

        if (_tower.Health >= _tower.MaxHealth) return false;

        float missingHealthPercentage = 1f - (float)_tower.Health / _tower.MaxHealth;

        int costAmount = 0;

        foreach (KeyValuePair<ResourceType, ResourceCost> kvp in _tower.TotalResourceConsumed) {
            costAmount = Mathf.CeilToInt(kvp.Value.ResourceAmount * missingHealthPercentage);
            _repairCost.Add(new ResourceCost(kvp.Value.ResourceMaterial, costAmount));
        }

        return true;
    }

    public void RepairTower() {
        if (_tower == null) return;

        ResourceCost[] temp = _repairCost.ToArray();

        if (Inventory.Instance.HasEnoughResources(temp)) {
            Debug.Log("Enough resources!");

            foreach (ResourceCost cost in temp) {
                Inventory.Instance.ConsumeItem(
                    cost.ResourceMaterial,
                    cost.ResourceAmount
                );
            }

            _tower.ApplyLevelStats();
            _tower.RepairToMaxHealth();
            _healthbar.Initialize(_tower.MaxHealth, _tower.Health);

            UpdateRepairGUI(_tower);
        }
        else {
            Debug.Log("Not enough resources!");
        }
    }
}
