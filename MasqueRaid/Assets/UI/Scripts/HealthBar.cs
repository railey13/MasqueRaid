using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour {
    [SerializeField] Slider _healthSlider;
    [SerializeField] TextMeshProUGUI _healthText;

    private int _maxHealth = 1;
    private int _currentHealth = 1;

    public void Initialize(int maxHP, int hp) {
        SetMaxHealth(maxHP);
        SetHealth(hp);
    }

    public void SetMaxHealth(int maxHealth) {
        _maxHealth = maxHealth;
        _healthSlider.maxValue = _maxHealth;
        _healthSlider.value = _maxHealth;
    }

    public void SetHealth(int hp) {
        _currentHealth = hp;
        _healthSlider.value = _currentHealth;
        _healthText.text = _currentHealth + " / " + _maxHealth;
    }
}
