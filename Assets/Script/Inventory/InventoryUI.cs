/*
 * Marlow Greenan
 * Created:         12/08/2026
 * Last Updated:    12/08/2026
 */
using MarUtility.ExecutionManagement;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : Manager
{
    [SerializeField, ReadOnly]
    private ActInventory inventory;
    [SerializeField, Required]
    private GameObject _slotPrefab;
    [SerializeField, Required]
    private Transform _slotHolder;

    [SerializeField, ReadOnly]
    private List<ItemSlotUI> slots = new List<ItemSlotUI>();

    #region GS
    public ActInventory Inventory { get => inventory; }
    #endregion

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
        inventory.Data.OnDropStack += DespawnSlot;
    }
    private void OnDestroy()
    {
        inventory.Data.OnNewStack -= SpawnSlot;
        inventory.Data.OnDropStack -= DespawnSlot;
    }

    //Spawns a new inventory slot.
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

        slot.Initialize(this, slots.Count);
        slot.Link(stack.Amount, stack.Item.Icon);
        slots.Add(slot);
    }
    
    //Despawns an inventory slot.

    public void DespawnSlot(int index)
    {
        Destroy(slots[index].gameObject);
        slots.RemoveAt(index);
    }
}
