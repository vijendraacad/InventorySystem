using UnityEngine;

public class ItemUsage : MonoBehaviour
{
    [Header("References")]
    public Inventory inventory;
    public PlayerStats playerStats;

    // Uses a consumable item from the inventory.
    public bool UseItem(string itemId)
    {
        if (inventory == null || playerStats == null)
        {
            Debug.LogError("Inventory or PlayerStats is not assigned!");
            return false;
        }

        ItemDefinition item = null;

        // Find the item in the inventory.
        foreach (InventorySlot slot in inventory.slots)
        {
            if (!slot.IsEmpty && slot.item.itemId == itemId)
            {
                item = slot.item;
                break;
            }
        }

        if (item == null)
        {
            Debug.LogWarning("Item not found in inventory!");
            return false;
        }

        // Only consumable items can be used.
        if (item.itemType != ItemType.Consumable)
        {
            Debug.LogWarning("This item cannot be consumed!");
            return false;
        }

        bool effectApplied = false;

        // Restore health.
        if (item.healthRestore > 0 &&
            playerStats.currentHealth < playerStats.maxHealth)
        {
            playerStats.RestoreHealth(item.healthRestore);
            effectApplied = true;
        }

        // Restore mana.
        if (item.manaRestore > 0 &&
            playerStats.currentMana < playerStats.maxMana)
        {
            playerStats.RestoreMana(item.manaRestore);
            effectApplied = true;
        }

        if (!effectApplied)
        {
            Debug.Log("No effect needed. Item was not consumed.");
            return false;
        }

        // Remove one item after successfully applying its effect.
        inventory.RemoveItem(itemId, 1);

        Debug.Log("Used " + item.displayName);

        return true;
    }
}
