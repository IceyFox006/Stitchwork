/*
 * Marlow Greenan
 * Created:         11/30/2026
 * Last Updated:    11/30/2025
 */
using NaughtyAttributes;
using UnityEngine;

public class ActInventory : MonoBehaviour
{
    [SerializeField]
    private InventoryData _inventory;

    //SIMULATION
    [SerializeField, BoxGroup("Simulation")]
    private int _simIndex;
    [SerializeField, BoxGroup("Simulation")]
    private SO_Item _simItem;
    [SerializeField, BoxGroup("Simulation")]
    private int _simAmount;
    [SerializeField, BoxGroup("Simulation"), OnValueChanged("OnVC_SimInventory")]
    private ActInventory _simInventory;

    #region GS

    public InventoryData Inventory { get => _inventory; set => _inventory = value; }
    #endregion

    #region Inspector
    [Button("Add To Stack")]
    private void SimAddToStack()
    => _inventory.AddToStack(new ItemStack(_simItem, _simAmount));
    [Button("Remove From Stack")]
    private void SimRemoveFromStack()
        => _inventory.RemoveFromStack(_simIndex, _simAmount);

    [Button("Drop Stack")]
    private void SimDropStack()
        => _inventory.DropStack(_simIndex);

    [Button("Drop Inventory")]
    private void SimDropInventory()
        => _inventory.DropInventory();

    [Button("Transfer Stack")]
    private void SimTransferStack()
        => _inventory.TransferStack(_simInventory.Inventory, _simIndex, _simAmount);

    [Button("Transfer Inventory")]
    private void SimTransferInventory()
        => _inventory.TransferInventory(_simInventory.Inventory);

    //ON VALUE CHANGED
    private void OnVC_SimInventory()
    {
        if (_simInventory == this)
        {
            _simInventory = null;
            Debug.LogError($"Sim inventory {gameObject.name} cannot be set to itself.\nChoose a different inventory.");
        }
    }
    #endregion
}
