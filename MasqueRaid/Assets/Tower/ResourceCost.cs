using UnityEngine;
[System.Serializable]
public class ResourceCost
{
   
    [SerializeField] private ScriptableDrops _material;
    [SerializeField] private int _amount;


    public int ResourceAmount
    {

        get { return _amount; }

        set { _amount = value; }
    }

    public ScriptableDrops ResourceMaterial
    {
        get { return _material; }

        set { _material = value; }
    }


    public ResourceCost(ScriptableDrops material, int amount) {
        _material = material;
        _amount = amount;
    }
}
