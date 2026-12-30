using UnityEngine;
using TMPro;

public class EquipmentUI : MonoBehaviour
{
    [Header("References")]
    public EquipmentSystem equipmentSystem;

    [Header("UI Text References")]
    public TMP_Text weaponText;
    public TMP_Text armorText;
    public TMP_Text attackText;
    public TMP_Text defenseText;

    private void Update()
    {
        UpdateEquipmentUI();
    }

    private void UpdateEquipmentUI()
    {
        if (equipmentSystem == null ||
            equipmentSystem.playerStats == null)
            return;

        // Display equipped weapon
        weaponText.text = equipmentSystem.equippedWeapon != null
            ? "Weapon: " + equipmentSystem.equippedWeapon.displayName
            : "Weapon: None";

        // Display equipped armor
        armorText.text = equipmentSystem.equippedArmor != null
            ? "Armor: " + equipmentSystem.equippedArmor.displayName
            : "Armor: None";

        // Display current combat stats
        attackText.text =
            "Attack: " + equipmentSystem.playerStats.CurrentAttack;

        defenseText.text =
            "Defense: " + equipmentSystem.playerStats.CurrentDefense;
    }
}
