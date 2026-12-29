using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;

    public Transform slotsParent;

    public InventorySlot slotPrefab;

    public int slotCount = 16;

    private List<InventorySlot> slots = new List<InventorySlot>();

    void Start()
    {
        CreateSlots();
        RefreshUI();
    }

    void CreateSlots()
    {
        for (int i = 0; i < slotCount; i++)
        {
            InventorySlot slot = Instantiate(slotPrefab, slotsParent);
            slots.Add(slot);
        }
    }

    public void RefreshUI()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            InventoryItem item = InventoryManager.Instance.items[i];

            if (item != null)
            {
                slots[i].SetItem(item);
            }
            else
            {
                slots[i].SetEmpty();
            }
        }
    }
}
