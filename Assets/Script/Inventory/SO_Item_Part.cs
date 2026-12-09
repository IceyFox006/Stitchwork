using UnityEngine;

[CreateAssetMenu(fileName = "ItemP_", menuName = "Scriptable Objects/Item/Part")]
public class SO_Item_Part : ScriptableObject
{
    [SerializeField]
    private EClade _clade;
}

public enum EClade
{
    NONE = 0 << 000,
    AVIAN = 1 << 100,
}