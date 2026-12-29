using System;
using System.Collections.Generic;

[Serializable]
public class InventorySaveData
{
    public List<InventorySlotSaveData> slots = new List<InventorySlotSaveData>();
}

[Serializable]
public class InventorySlotSaveData
{
    public bool isOccupied;
    public string itemID;
    public string itemName;
    public int quantity;
}
