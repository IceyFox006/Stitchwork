/*
 * Marlow Greenan
 * Created:         12/08/2026
 * Last Updated:    12/08/2026
 */
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    private InventoryUI ownerInvUI;

    //VISUAL
    [SerializeField, Required, BoxGroup("Visuala")]
    private TMP_Text _itemAmountText;
    [SerializeField, Required, BoxGroup("Visual")]
    private Image _itemIcon;

    [SerializeField, ReadOnly]
    private int index = -1;

    public void Initialize(InventoryUI invUI, int i)
    {
        ownerInvUI = invUI;
        index = i;

        ownerInvUI.Inventory.Data.Items[index].OnAmountChange += Link;
    }

    private void OnDestroy()
    {
        //ownerInvUI.Inventory.Data.Items[index].OnAmountChange -= Link;
    }

    //Links the visuals to the input.
    public void Link(int amount)
        => ChangeAmountText(amount);
    public void Link(int amount, Sprite icon)
    {
        ChangeAmountText(amount);
        _itemIcon.sprite = icon;
    }

    //Changes the amount text.
    private void ChangeAmountText(int amount)
    {
        _itemAmountText.text = amount.ToString();
    }
}
