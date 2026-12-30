
using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    [Header("References")]
    public Inventory inventory;
    public ItemDatabase itemDatabase;
    public ItemUsage itemUsage;
    public EquipmentSystem equipmentSystem;

    private void Start()
    {
        if (inventory == null || itemDatabase == null)
        {
            Debug.LogError("Inventory or ItemDatabase is not assigned!");
            return;
        }

        AddTestItems();

        itemUsage.UseItem("health_potion");
        itemUsage.UseItem("mana_potion");
        equipmentSystem.EquipItem("iron_sword");
        equipmentSystem.EquipItem("leather_armor");

        //equipmentSystem.UnequipWeapon();
        //equipmentSystem.UnequipArmor();
    }

    private void AddTestItems()
    {
        inventory.AddItem(
            itemDatabase.GetItemById("health_potion"), 5
        );

        inventory.AddItem(
            itemDatabase.GetItemById("mana_potion"), 3
        );

        inventory.AddItem(
            itemDatabase.GetItemById("iron_sword"), 1
        );

        inventory.AddItem(
            itemDatabase.GetItemById("leather_armor"), 1
        );

        inventory.AddItem(
            itemDatabase.GetItemById("wood"), 25
        );

        Debug.Log("Test items added to inventory!");
    }
}
