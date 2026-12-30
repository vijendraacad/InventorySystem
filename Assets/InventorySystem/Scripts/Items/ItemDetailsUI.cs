using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDetailsUI : MonoBehaviour
{
    [Header("UI References")]
    public Image itemIcon;
    public TMP_Text itemNameText;
    public TMP_Text itemTypeText;
    public TMP_Text itemDescriptionText;

    [Header("Item Details")]
    public TMP_Text itemStatsText;

    public void ShowItemDetails(ItemDefinition item)
    {
        if (item == null)
            return;

        // Show the details panel
        gameObject.SetActive(true);

        // Display item icon
        if (itemIcon != null)
            itemIcon.sprite = item.icon;

        // Display item name
        if (itemNameText != null)
            itemNameText.text = item.displayName;

        // Display item type
        if (itemTypeText != null)
            itemTypeText.text = "Type: " + item.itemType;

        // Display item description
        if (itemDescriptionText != null)
            itemDescriptionText.text = item.description;

        // Display item stats
        if (itemStatsText != null)
        {
            string stats = "Max Stack: " + item.maxStack;

            if (item.itemType == ItemType.Consumable)
            {
                stats += "\nHealth Restore: " + item.healthRestore;
                stats += "\nMana Restore: " + item.manaRestore;
            }
            else if (item.itemType == ItemType.Weapon)
            {
                stats += "\nAttack Bonus: " + item.attackBonus;
            }
            else if (item.itemType == ItemType.Armor)
            {
                stats += "\nDefense Bonus: " + item.defenseBonus;
            }

            itemStatsText.text = stats;
        }
    }

    public void CloseDetails()
    {
        gameObject.SetActive(false);
    }
}
