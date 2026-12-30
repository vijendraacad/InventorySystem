using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    [Header("Mana Settings")]
    public int maxMana = 100;
    public int currentMana = 50;

    [Header("Combat Settings")]
    public int baseAttack = 10;
    public int baseDefense = 5;

    public int CurrentAttack
    {
        get { return baseAttack; }
    }

    public int CurrentDefense
    {
        get { return baseDefense; }
    }

    // Restore player health.
    public void RestoreHealth(int amount)
    {
        if (amount <= 0)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth + amount,
            0,
            maxHealth
        );

        Debug.Log("Health: " + currentHealth + "/" + maxHealth);
    }

    // Restore player mana.
    public void RestoreMana(int amount)
    {
        if (amount <= 0)
            return;

        currentMana = Mathf.Clamp(
            currentMana + amount,
            0,
            maxMana
        );

        Debug.Log("Mana: " + currentMana + "/" + maxMana);
    }

    // Reduce player health.
    public void TakeDamage(int amount)
    {
        if (amount <= 0)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth - amount,
            0,
            maxHealth
        );

        Debug.Log("Health: " + currentHealth + "/" + maxHealth);
    }
}
