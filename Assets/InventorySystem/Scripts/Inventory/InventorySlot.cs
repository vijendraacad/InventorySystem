using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemDefinition item;
    public int quantity;

    public bool IsEmpty
    {
        get { return item == null || quantity <= 0; }
    }

    public bool CanStack(ItemDefinition newItem)
    {
        if (IsEmpty || newItem == null)
            return false;

        return item.itemId == newItem.itemId &&
               quantity < item.maxStack;
    }

    public void SetItem(ItemDefinition newItem, int amount = 1)
    {
        item = newItem;
        quantity = newItem == null ? 0 : Mathf.Clamp(amount, 0, newItem.maxStack);
    }

    public void Clear()
    {
        item = null;
        quantity = 0;
    }
}
