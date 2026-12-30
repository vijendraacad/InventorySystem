using UnityEngine;

public enum ItemType { Material, Consumable, Weapon, Armor }
public enum EquipmentSlotType { None, Weapon, Armor }

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Items/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    [Header("Identity")]
    public string itemId;
    public string displayName;
    [TextArea(2, 5)] public string description;
    public Sprite icon;
    public ItemType itemType;

    [Header("Stacking")]
    [Min(1)] public int maxStack = 99;

    [Header("Consumable Effects")]
    [Min(0)] public int healthRestore;
    [Min(0)] public int manaRestore;

    [Header("Equipment Bonuses")]
    public EquipmentSlotType equipmentSlot;
    public int attackBonus;
    public int defenseBonus;

    private void OnValidate()
    {
        maxStack = Mathf.Max(1, maxStack);
        if (itemType == ItemType.Weapon) { equipmentSlot = EquipmentSlotType.Weapon; maxStack = 1; }
        else if (itemType == ItemType.Armor) { equipmentSlot = EquipmentSlotType.Armor; maxStack = 1; }
        else equipmentSlot = EquipmentSlotType.None;
    }
}
