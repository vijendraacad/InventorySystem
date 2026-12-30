using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Header("Item Settings")]
    public ItemDefinition item;
    public int quantity = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Inventory playerInventory = other.GetComponent<Inventory>();

        if (playerInventory == null)
            return;

        bool added = playerInventory.AddItem(item, quantity);

        if (added)
        {
            Debug.Log(
                "Picked up " + quantity + " " + item.displayName
            );

            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Inventory is full!");
        }
    }
}
