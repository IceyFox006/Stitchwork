using NaughtyAttributes;
using UnityEngine;
using MarUtility.ExecutionManagement;

public class InventoryUI : Manager
{
    [SerializeField, ReadOnly]
    private ActInventory inventory;
    [SerializeField, Required]
    private GameObject _slotPrefab;
    [SerializeField, Required]
    private Transform _slotHolder;

    public override void Initialize()
    {
        inventory = GetComponentInParent<ActInventory>();

        //Check for ActInventory component.
        if (inventory == null)
        {
            Debug.LogError("InventoryUI could not find an ActInventory in parent.");
            return;
        }

        inventory.Data.OnNewStack += SpawnSlot;
    }

    public void SpawnSlot(ItemStack stack)
    {
        ItemSlotUI slot = Instantiate(_slotPrefab, _slotHolder).GetComponent<ItemSlotUI>();

        //Check for ItemSlotUI component.
        if (slot == null)
        {
            Debug.LogError("Aborted spawn item slot due to not having a ItemSlotUI component");
            Destroy(slot);
            return;
        }

        slot.Link(stack.Amount, stack.Item.Icon);
    }
}
