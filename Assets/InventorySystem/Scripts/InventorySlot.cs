using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image itemIcon;
    public TMP_Text nameText;
    public TMP_Text quantityText;

    public void SetItem(InventoryItem item)
    {
        itemIcon.sprite = item.itemIcon;
        itemIcon.enabled = item.itemIcon != null;
        nameText.text = item.itemName;
        quantityText.text = string.Format("x{0}", item.quantity);
    }

    public void SetEmpty()
    {
        itemIcon.sprite = null;
        itemIcon.enabled = false;
        nameText.text = "";
        quantityText.text = "";
    }
}
