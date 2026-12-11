using UnityEngine;
using UnityEngine.UI;

// TEMP CLASS
public class Boss : MonoBehaviour {
    [SerializeField] private GameObject _gameOverSceen;
    [SerializeField] private Text _gameOverText;

    void OnDeath() {
        _gameOverSceen.SetActive(true);
        _gameOverText.text = "Game Over";
        Time.timeScale = 0f;
    }
}
