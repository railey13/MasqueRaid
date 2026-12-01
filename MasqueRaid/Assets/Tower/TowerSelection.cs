
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class TowerSelection : MonoBehaviour
{
    private Tower _selectedTower;
    [SerializeField] private GameObject _towerMenuPanel;
    [SerializeField] private TextMeshProUGUI _towerInfo;

    private TowerUpgrade _towerUpgrade;
    private TowerRepair _towerRepair;
    private HealthBar _towerHealthBar;

    public void Awake() {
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
            Vector2 worldPostion = Camera.main.ScreenToWorldPoint(mousePosition);
            CheckInteractable(worldPostion);
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame) {
            CloseWindow();
        }
    }

    public void CheckInteractable(Vector2 worldPostion) {
        RaycastHit2D hit = Physics2D.Raycast(worldPostion, Vector2.zero);
        if (hit.collider != null) {
            Tower tower = hit.collider.transform.root.GetComponent<Tower>();
            if (tower != null) {
                _selectedTower = tower;
                _towerInfo.text = "Tower - Lvl. " + _selectedTower.CurrentLevel;
                _towerMenuPanel.SetActive(true);
                UpdateTowerGUI();

                _towerHealthBar.Initialize(_selectedTower.MaxHealth, _selectedTower.Health);
                Time.timeScale = 0f; 
            }
        }
    }

    public void UpgradeSelectedTower()
    {
        if (_selectedTower != null) { 
            _towerUpgrade.UpgradeTower();
            Debug.Log("Upgraded Tower: " + _selectedTower.name);
            UpdateTowerGUI();

            //CloseWindow();
        }
    }

    public void RepairSelectedTower() {
        if (_selectedTower != null) {
            _towerRepair.RepairTower();
            Debug.Log("Repaired Tower: " + _selectedTower.name);
            UpdateTowerGUI();

            //CloseWindow();
        }
    }

    private void UpdateTowerGUI() {
        _towerUpgrade.UpdateUpgradeGUI(_selectedTower);
        _towerRepair.UpdateRepairGUI(_selectedTower);
    }

    public void CloseWindow() {
        _towerMenuPanel.SetActive(false);
        _selectedTower = null;
        Time.timeScale = 1f;
    }
}





