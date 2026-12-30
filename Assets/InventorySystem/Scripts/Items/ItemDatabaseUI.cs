using UnityEngine;

public class ItemDatabaseUI : MonoBehaviour
{
    [Header("Database Reference")]
    public ItemDatabase itemDatabase;

    [Header("Item Card References")]
    public Transform itemListContainer;
    public GameObject itemCardPrefab;

    [Header("Item Details Reference")]
    public ItemDetailsUI itemDetailsUI;

    private void Start()
    {
        DisplayAllItems();
    }

    public void DisplayAllItems()
    {
        if (itemDatabase == null ||
            itemListContainer == null ||
            itemCardPrefab == null ||
            itemDetailsUI == null)
        {
            Debug.LogError(
                "Item Database UI references are missing!"
            );
            return;
        }

        // Remove previously generated item cards
        foreach (Transform child in itemListContainer)
        {
            Destroy(child.gameObject);
        }

        // Create a card for every item
        foreach (ItemDefinition item in itemDatabase.items)
        {
            if (item == null)
                continue;

            GameObject card = Instantiate(
                itemCardPrefab,
                itemListContainer
            );

            card.SetActive(true);

            ItemCardUI cardUI = card.GetComponent<ItemCardUI>();

            if (cardUI != null)
            {
                cardUI.Setup(item, itemDetailsUI);
            }
            else
            {
                Debug.LogError(
                    "ItemCardUI component is missing from ItemCard prefab!"
                );
            }
        }

        Debug.Log("All database items displayed successfully!");
    }
}
