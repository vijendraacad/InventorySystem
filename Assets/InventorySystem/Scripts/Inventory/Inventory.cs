
using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int capacity = 20;

    [Header("Inventory Slots")]
    public List<InventorySlot> slots = new List<InventorySlot>();

    // Notifies the UI when the inventory changes.
    public event Action OnInventoryChanged;

    private void Awake()
    {
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        while (slots.Count < capacity)
        {
            slots.Add(new InventorySlot());
        }

        while (slots.Count > capacity)
        {
            slots.RemoveAt(slots.Count - 1);
        }
    }

    // Checks whether the complete amount can fit.
    public bool CanAddItem(ItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0 || item.maxStack <= 0)
            return false;

        InitializeSlots();

        int availableSpace = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty)
            {
                availableSpace += item.maxStack;
            }
            else if (slot.item.itemId == item.itemId)
            {
                availableSpace += item.maxStack - slot.quantity;
            }

            if (availableSpace >= amount)
                return true;
        }

        return false;
    }

    // Adds an item to the inventory.
    // Returns false if the complete amount cannot fit.
    public bool AddItem(ItemDefinition item, int amount = 1)
    {
        if (!CanAddItem(item, amount))
            return false;

        int remaining = amount;

        // First, fill existing stacks.
        foreach (InventorySlot slot in slots)
        {
            if (slot.CanStack(item))
            {
                int space = item.maxStack - slot.quantity;
                int toAdd = Mathf.Min(space, remaining);

                slot.quantity += toAdd;
                remaining -= toAdd;

                if (remaining <= 0)
                    break;
            }
        }

        // Then use empty slots.
        foreach (InventorySlot slot in slots)
        {
            if (remaining <= 0)
                break;

            if (slot.IsEmpty)
            {
                int toAdd = Mathf.Min(item.maxStack, remaining);
                slot.SetItem(item, toAdd);
                remaining -= toAdd;
            }
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    // Removes an item using its unique ID.
    public bool RemoveItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            return false;

        if (GetItemCount(itemId) < amount)
            return false;

        int remaining = amount;

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty || slot.item.itemId != itemId)
                continue;

            int toRemove = Mathf.Min(slot.quantity, remaining);

            slot.quantity -= toRemove;
            remaining -= toRemove;

            if (slot.quantity <= 0)
                slot.Clear();

            if (remaining <= 0)
                break;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    // Returns the total quantity of an item.
    public int GetItemCount(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            return 0;

        InitializeSlots();

        int total = 0;

        foreach (InventorySlot slot in slots)
        {
            if (!slot.IsEmpty && slot.item.itemId == itemId)
            {
                total += slot.quantity;
            }
        }

        return total;
    }

    // Removes everything from the inventory.
    public void ClearInventory()
    {
        foreach (InventorySlot slot in slots)
        {
            slot.Clear();
        }

        OnInventoryChanged?.Invoke();
    }
}
