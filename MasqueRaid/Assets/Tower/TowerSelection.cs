
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerSelection : MonoBehaviour
{
    private TowerBase _selectedTower;

    [SerializeField] private GameObject _towerMenuPanel;
    [SerializeField] private TextMeshProUGUI _towerInfo;

    private TowerUpgrade _towerUpgrade;
    private TowerRepair _towerRepair;
    private HealthBar _towerHealthBar;

    public void Awake()
    {
        _towerUpgrade = GetComponent<TowerUpgrade>();
        _towerRepair = GetComponent<TowerRepair>();
        _towerHealthBar = GetComponent<HealthBar>();
    }

    private void Start()
    {
        _towerMenuPanel.SetActive(false);
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Vector2 worldPosition =
                Camera.main.ScreenToWorldPoint(mousePosition);

            CheckInteractable(worldPosition);
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            CloseWindow();
        }
    }

    public void CheckInteractable(Vector2 worldPosition)
    {
        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

        if (hit.collider != null)
        {
            TowerBase tower =
                hit.collider.transform.root.GetComponent<TowerBase>();

            if (tower != null)
            {
                _selectedTower = tower;

                _towerInfo.text =
                    "Tower - Lvl. " + _selectedTower.CurrentLevel;

                _towerMenuPanel.SetActive(true);

                UpdateTowerUI();

                _towerHealthBar.Initialize(
                    _selectedTower.MaxHealth,
                    _selectedTower.Health
                );

                Time.timeScale = 0f;
            }
        }
    }

    public void UpgradeSelectedTower()
    {
        if (_selectedTower != null)
        {
            _towerUpgrade.UpgradeTower();
            UpdateTowerUI();
        }
    }

    public void RepairSelectedTower()
    {
        if (_selectedTower != null)
        {
            _towerRepair.RepairTower();
            UpdateTowerUI();
        }
    }

    private void UpdateTowerUI()
    {
        _towerUpgrade.UpdateUpgradeUI(_selectedTower);
        _towerRepair.UpdateRepairUI(_selectedTower);
        _towerInfo.text = "Tower - Lvl. " + _selectedTower.CurrentLevel;
    }

    public void CloseWindow()
    {
        _towerMenuPanel.SetActive(false);
        _selectedTower = null;
        Time.timeScale = 1f;
    }
}
