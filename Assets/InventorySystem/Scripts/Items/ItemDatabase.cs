
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ItemDatabase",
    menuName = "Game/Items/Item Database"
)]
public class ItemDatabase : ScriptableObject
{
    [Header("All Game Items")]
    public List<ItemDefinition> items = new List<ItemDefinition>();

    private Dictionary<string, ItemDefinition> itemLookup =
        new Dictionary<string, ItemDefinition>();

    private void OnEnable()
    {
        BuildDatabase();
    }

    public void BuildDatabase()
    {
        itemLookup.Clear();

        foreach (ItemDefinition item in items)
        {
            if (item == null)
                continue;

            if (string.IsNullOrWhiteSpace(item.itemId))
            {
                Debug.LogWarning("An item has an empty Item ID.", item);
                continue;
            }

            if (itemLookup.ContainsKey(item.itemId))
            {
                Debug.LogWarning(
                    "Duplicate Item ID: " + item.itemId,
                    item
                );
                continue;
            }

            itemLookup.Add(item.itemId, item);
        }
    }

    public ItemDefinition GetItemById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        if (itemLookup.Count != items.Count)
            BuildDatabase();

        itemLookup.TryGetValue(id, out ItemDefinition item);

        return item;
    }
}
