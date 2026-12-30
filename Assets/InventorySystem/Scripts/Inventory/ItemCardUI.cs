using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemCardUI : MonoBehaviour
{
    [Header("Card UI References")]
    public Image itemIcon;
    public TMP_Text itemNameText;
    public TMP_Text itemTypeText;
    public TMP_Text itemDetailsText;

    [Header("Button Reference")]
    public Button cardButton;

    private ItemDefinition currentItem;
    private ItemDetailsUI detailsUI;

    public void Setup(ItemDefinition item, ItemDetailsUI details)
    {
        if (item == null)
            return;

        currentItem = item;
        detailsUI = details;

        if (itemIcon != null)
            itemIcon.sprite = item.icon;

        if (itemNameText != null)
            itemNameText.text = item.displayName;

        if (itemTypeText != null)
            itemTypeText.text = "Type: " + item.itemType;

        if (itemDetailsText != null)
        {
            string info = "Max Stack: " + item.maxStack;

            if (item.itemType == ItemType.Consumable)
            {
                info += "\nHealth: " + item.healthRestore;
                info += "\nMana: " + item.manaRestore;
            }
            else if (item.itemType == ItemType.Weapon)
            {
                info += "\nAttack: " + item.attackBonus;
            }
            else if (item.itemType == ItemType.Armor)
            {
                info += "\nDefense: " + item.defenseBonus;
            }

            itemDetailsText.text = info;
        }

        if (cardButton != null)
        {
            cardButton.onClick.RemoveAllListeners();
            cardButton.onClick.AddListener(OnCardClicked);
        }
    }

    private void OnCardClicked()
    {
        if (detailsUI != null && currentItem != null)
        {
            detailsUI.ShowItemDetails(currentItem);
        }
    }
}
