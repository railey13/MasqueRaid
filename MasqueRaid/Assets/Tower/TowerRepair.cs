
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerRepair : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private TextMeshProUGUI _repairDetail;
    [SerializeField] private Button _repairButton;
    [SerializeField]
    private List<GameObject> _repairRequirements =
        new List<GameObject>();
    [SerializeField] private HealthBar _healthbar;

    private TowerBase _tower;
    private List<ResourceCost> _repairCost = new List<ResourceCost>();

    public void UpdateRepairUI(TowerBase tower)
    {
        _tower = tower;

        foreach (GameObject row in _repairRequirements)
        {
            row.SetActive(false);
        }

        if (_tower == null)
        {
            _repairDetail.text = "";
            return;
        }

        TowerLevelData currentLevelData =
            _tower.TowerLevelData.TowerLevels[_tower.CurrentLevel - 1];

        _repairDetail.text =
            $"HP: {_tower.Health} -> {currentLevelData.Health}\n";

        if (_tower is Tower regularTower)
        {
            _repairDetail.text +=
                $"Damage: {regularTower.Damage}\n" +
                $"Range: {regularTower.Range}\n" +
                $"Fire Rate: {regularTower.FireRate}/s\n";
        }

        if (!DetermineRepairCost())
        {
            _repairButton.interactable = false;
            return;
        }
        else
        {
            _repairButton.interactable = true;
        }

        for (int i = 0; i < _repairRequirements.Count; i++)
        {
            GameObject obj = _repairRequirements[i];

            if (i < _repairCost.Count)
            {
                obj.SetActive(true);

                ResourceCost resourceCost = _repairCost[i];

                TextMeshProUGUI costText =
                    obj.GetComponentInChildren<TextMeshProUGUI>();

                Image costImage =
                    obj.GetComponentInChildren<Image>();

                if (costText != null)
                {
                    costText.text = resourceCost.ResourceAmount.ToString();
                }

                if (costImage != null)
                {
                    costImage.sprite = resourceCost.ResourceMaterial._sprite;
                }
            }
        }
    }

    public bool DetermineRepairCost()
    {
        _repairCost.Clear();

        if (_tower.Health >= _tower.MaxHealth)
            return false;

        float missingHealthPercentage =
            1f - (float)_tower.Health / _tower.MaxHealth;

        foreach (KeyValuePair<ResourceType, ResourceCost> kvp
                 in _tower.TotalResourceConsumed)
        {
            int costAmount = Mathf.CeilToInt(
                kvp.Value.ResourceAmount * missingHealthPercentage
            );

            _repairCost.Add(
                new ResourceCost(kvp.Value.ResourceMaterial, costAmount)
            );
        }

        return true;
    }

    public void RepairTower()
    {
        if (_tower == null)
            return;

        ResourceCost[] temp = _repairCost.ToArray();

        if (Inventory.Instance.HasEnoughResources(temp))
        {
            Debug.Log("Enough resources!");

            foreach (ResourceCost cost in temp)
            {
                Inventory.Instance.ConsumeItem(
                    cost.ResourceMaterial,
                    cost.ResourceAmount
                );
            }

            _tower.ApplyLevelStats();
            _tower.RepairToMaxHealth();

            _healthbar.Initialize(
                _tower.MaxHealth,
                _tower.Health
            );
        }
        else
        {
            Debug.Log("Not enough resources!");
        }
    }
}
