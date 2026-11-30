using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour, ITakeDamage {
    [Header("Attributes")]
    [SerializeField] private int _playerMaxHealth = 50;
    [SerializeField] private int _playerHealth = 50;
    [SerializeField] private float _fireRate = 0.5f;
    [SerializeField] private float _projectileDmg = 1f;

    [Header("Others")]
    [SerializeField] private GameObject _projectile;
    [SerializeField] private Transform _anchorPos;
    [SerializeField] private HealthBar _healthBar;


    public GameObject GameOver;
    public Text GameOverText;


    private PlayerAction _inputActions;
    private PlayerMovement _playerMovement;
    private bool _isFiring = false;
    private float _nextFireTime = 0f;

    public int PlayerMaxHealth { get { return _playerMaxHealth; } }
    public int PlayerHealth { get { return _playerHealth; } set { _playerHealth = value; } }

    private void Awake() {
        _inputActions = new PlayerAction();
        
        _playerMovement = GetComponent<PlayerMovement>();
        _healthBar.Initialize(_playerMaxHealth, _playerHealth);
    }

    private void OnAttackPerformed(InputAction.CallbackContext context) => _isFiring = true;
    private void OnAttackCanceled(InputAction.CallbackContext context) => _isFiring = false;

    private void Update() {
        if (_isFiring && Time.time >= _nextFireTime) {
            _nextFireTime = Time.time + _fireRate;
            Attack();
        }
    }

    private void Attack() {
        GameObject proj = Instantiate(_projectile, _anchorPos.position, Quaternion.identity);
        proj.GetComponent<PlayerProjectile>().Initialize(_playerMovement.AimDirection, _projectileDmg);
    }

    // placeholder for taking damage
    //public void TakeDamage() {
    //    _playerHealth -= 1f;
    //    _healthBar.SetHealth(_playerHealth);
    //    if (_playerHealth <= 0) {
    //        Destroy(gameObject);
    //    }
    //}

    public void TakeDamage(float damage)
    {
        _playerHealth -= Mathf.CeilToInt(damage);

        _healthBar.SetHealth(_playerHealth);
        if (_playerHealth <= 0)
        {
            
            GameOver.SetActive(true);
            GameOverText.text = "Game Over";
            Time.timeScale = 0f; 
        }
    }

    private void OnEnable() {
        _inputActions.Enable();
        _inputActions.Player.Attack.performed += OnAttackPerformed;
        _inputActions.Player.Attack.canceled += OnAttackCanceled;
    }

    private void OnDisable() {
        _inputActions.Player.Attack.performed -= OnAttackPerformed;
        _inputActions.Player.Attack.canceled -= OnAttackCanceled;
        _inputActions.Disable();
    }
}



