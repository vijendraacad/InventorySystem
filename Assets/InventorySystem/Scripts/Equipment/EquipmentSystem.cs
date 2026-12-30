using UnityEngine;

public class EquipmentSystem : MonoBehaviour
{
    [Header("References")]
    public Inventory inventory;
    public PlayerStats playerStats;

    [Header("Equipped Items")]
    public ItemDefinition equippedWeapon;
    public ItemDefinition equippedArmor;

    [Header("Equipment Bonuses")]
    public int totalAttackBonus;
    public int totalDefenseBonus;

    // Equip a weapon or armor item.
    public bool EquipItem(string itemId)
    {
        if (inventory == null || playerStats == null)
        {
            Debug.LogError("Inventory or PlayerStats is not assigned!");
            return false;
        }

        ItemDefinition item = null;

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

        if (item.itemType == ItemType.Weapon)
        {
            equippedWeapon = item;
            Debug.Log("Equipped weapon: " + item.displayName);
        }
        else if (item.itemType == ItemType.Armor)
        {
            equippedArmor = item;
            Debug.Log("Equipped armor: " + item.displayName);
        }
        else
        {
            Debug.LogWarning("This item cannot be equipped!");
            return false;
        }

        UpdateEquipmentStats();
        return true;
    }

    public void UnequipWeapon()
    {
        if (equippedWeapon == null)
        {
            Debug.Log("No weapon is equipped!");
            return;
        }

        Debug.Log("Unequipped weapon: " + equippedWeapon.displayName);

        equippedWeapon = null;

        UpdateEquipmentStats();
    }

    public void UnequipArmor()
    {
        if (equippedArmor == null)
        {
            Debug.Log("No armor is equipped!");
            return;
        }

        Debug.Log("Unequipped armor: " + equippedArmor.displayName);

        equippedArmor = null;

        UpdateEquipmentStats();
    }

    // Recalculate equipment bonuses.
    private void UpdateEquipmentStats()
    {
        totalAttackBonus = 0;
        totalDefenseBonus = 0;

        if (equippedWeapon != null)
            totalAttackBonus += equippedWeapon.attackBonus;

        if (equippedArmor != null)
            totalDefenseBonus += equippedArmor.defenseBonus;

        // Apply equipment bonuses to player stats
        playerStats.baseAttack = 10 + totalAttackBonus;
        playerStats.baseDefense = 5 + totalDefenseBonus;

        Debug.Log("Total Attack Bonus: " + totalAttackBonus);
        Debug.Log("Total Defense Bonus: " + totalDefenseBonus);

        Debug.Log("Player Attack: " + playerStats.CurrentAttack);
        Debug.Log("Player Defense: " + playerStats.CurrentDefense);
    }
}
