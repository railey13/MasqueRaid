using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    public static PlayerEquipment Instance { get; private set; }

    [SerializeField] private MaskData _equippedMask;

    public MaskData EquippedMask
    {
        get { return _equippedMask; }
    }

    private void Awake()
    {
        Instance = this;
    }

    public void EquipMask(MaskData mask)
    {
        _equippedMask = mask;
    }
}