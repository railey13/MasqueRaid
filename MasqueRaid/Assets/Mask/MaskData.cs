using UnityEngine;

[CreateAssetMenu(fileName = "MaskData", menuName = "Scriptable Objects/MaskData")]
public class MaskData : ScriptableObject
{
    [Header("Tower Bonuses")]
    [SerializeField] private float _damagePercentage;
    [SerializeField] private float _fireRatePercentage;
    [SerializeField] private float _projectileSizePercentage;

    public float DamagePercentage
    {
        get { return _damagePercentage; }
    }

    public float FireRatePercentage
    {
        get { return _fireRatePercentage; }
    }

    public float ProjectileSizePercentage
    {
        get { return _projectileSizePercentage; }
    }
}