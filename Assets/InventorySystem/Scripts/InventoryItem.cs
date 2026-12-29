using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    public string itemID;
    public string itemName;
    public int quantity;

    [System.NonSerialized] public Sprite itemIcon;

    public InventoryItem(string id,string name, Sprite icon, int amount)
    {
        itemID = id;
        itemName = name;
        itemIcon = icon;
        quantity = amount;
    }
}
