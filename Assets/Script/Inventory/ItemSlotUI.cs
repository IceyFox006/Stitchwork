using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField, Required]
    private TMP_Text _itemAmountText;
    [SerializeField, Required]
    private Image _itemIcon;

    public void Link(int amount, Sprite icon)
    {
        _itemAmountText.text = amount.ToString();
        _itemIcon.sprite = icon;
    }
}
