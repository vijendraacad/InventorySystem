using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Inventory Settings")]
    public int maxSlots = 16;

    public List<InventoryItem> items = new List<InventoryItem>();

    [Header("Inventory References")]
    public InventoryUI inventoryUI;

    public Sprite potionIcon;
    public Sprite coinIcon;
    public Sprite swordIcon;

    private string savePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        savePath = Path.Combine(Application.streamingAssetsPath, "inventory.json");
        InitializeInventory();
    }

    private void Start()
    {
        LoadInventory();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void InitializeInventory()
    {
        items.Clear();

        for (int i = 0; i < maxSlots; i++)
        {
            items.Add(null);
        }
    }

    // ADD ITEM
    public void AddItem(string itemID, string itemName, Sprite icon, int amount)
    {
        if (amount <= 0)
            return;

        InventoryItem existingItem = items.Find(item => item != null && item.itemID == itemID);

        if (existingItem != null)
        {
            existingItem.quantity += amount;
        }
        else
        {
            int emptySlot = items.FindIndex(item => item == null);

            if (emptySlot == -1)
            {
                Debug.Log("Inventory is Full!");
                return;
            }

            items[emptySlot] = new InventoryItem(itemID,itemName, icon, amount);
        }

        RefreshInventoryUI();
        SaveInventory();
    }

    // USE ITEM
    public bool UseItem(string itemID, int amount)
    {
        if (amount <= 0)
            return false;

        InventoryItem existingItem = items.Find(
            item => item != null &&
                    item.itemID == itemID
        );

        if (existingItem == null ||
            existingItem.quantity < amount)
        {
            Debug.Log("Item not available!");
            return false;
        }

        existingItem.quantity -= amount;

        if (existingItem.quantity <= 0)
        {
            int index = items.IndexOf(existingItem);
            items[index] = null;
        }

        RefreshInventoryUI();
        SaveInventory();

        return true;
    }

    // GET ICON USING ITEM ID
    private Sprite GetItemIcon(string itemID)
    {
        switch (itemID)
        {
            case "health_potion":
                return potionIcon;

            case "gold_coin":
                return coinIcon;

            case "iron_sword":
                return swordIcon;

            default:
                return null;
        }
    }

    // SAVE INVENTORY
    public void SaveInventory()
    {
        InventorySaveData saveData = new InventorySaveData();

        for (int i = 0; i < items.Count; i++)
        {
            InventoryItem item = items[i];

            if (item == null)
            {
                saveData.slots.Add(new InventorySlotSaveData());
            }
            else
            {
                saveData.slots.Add(new InventorySlotSaveData{
                        isOccupied = true,
                        itemID = item.itemID,
                        itemName = item.itemName,
                        quantity = item.quantity
                    }
                );
            }
        }

        string json = JsonUtility.ToJson(saveData, true);

        try
        {
            File.WriteAllText(savePath, json);
            Debug.Log("Inventory Saved: " + savePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Save Failed: " + e.Message);
        }
    }

    // LOAD INVENTORY
    public void LoadInventory()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No Save File Found. Starting New Inventory.");

            InitializeInventory();
            RefreshInventoryUI();
            return;
        }

        try
        {
            string json = File.ReadAllText(savePath);

            InventorySaveData saveData = JsonUtility.FromJson<InventorySaveData>(json);

            if (saveData == null || saveData.slots == null)
            {
                Debug.LogError("Invalid Inventory Save Data!");
                return;
            }

            InitializeInventory();

            int count = Mathf.Min(maxSlots, saveData.slots.Count);

            for (int i = 0; i < count; i++)
            {
                InventorySlotSaveData slot = saveData.slots[i];

                if (slot == null || !slot.isOccupied)
                    continue;

                if (slot.quantity <= 0 || string.IsNullOrEmpty(slot.itemID))
                    continue;

                items[i] = new InventoryItem(slot.itemID, slot.itemName, GetItemIcon(slot.itemID), slot.quantity);
            }

            Debug.Log("Inventory Loaded Successfully!");
            RefreshInventoryUI();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Load Failed: " + e.Message);
        }
    }

    private void RefreshInventoryUI()
    {
        if (inventoryUI != null)
        {
            inventoryUI.RefreshUI();
        }
    }

    // TESTING FUNCTIONS
    public void AddPotion()
    {
        AddItem("health_potion", "Health Potion", potionIcon, 1);
    }

    public void AddCoin()
    {
        AddItem("gold_coin", "Gold Coin", coinIcon, 10);
    }

    public void AddSword()
    {
        AddItem("iron_sword", "Iron Sword", swordIcon, 1);
    }
}
