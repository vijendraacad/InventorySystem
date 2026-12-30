
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public Inventory inventory;
    public RectTransform slotContainer;

    [Header("Grid Settings")]
    public int columns = 5;
    public Vector2 slotSize = new Vector2(90, 90);
    public Vector2 spacing = new Vector2(8, 8);

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshUI;
        }
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshUI;
        }
    }

    public void RefreshUI()
    {
        if (inventory == null || slotContainer == null)
            return;

        GridLayoutGroup grid =
            slotContainer.GetComponent<GridLayoutGroup>();

        if (grid == null)
            grid = slotContainer.gameObject.AddComponent<GridLayoutGroup>();

        grid.cellSize = slotSize;
        grid.spacing = spacing;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Mathf.Max(1, columns);

        // Remove the previous visual slots.
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }

        // Create a visual slot for every inventory slot.
        foreach (InventorySlot slot in inventory.slots)
        {
            CreateSlotUI(slot);
        }
    }

    private void CreateSlotUI(InventorySlot slot)
    {
        GameObject slotObject = new GameObject(
            "Inventory Slot",
            typeof(RectTransform),
            typeof(Image)
        );

        slotObject.transform.SetParent(slotContainer, false);

        Image background = slotObject.GetComponent<Image>();
        background.color = new Color(0.18f, 0.18f, 0.18f, 0.95f);

        // Item icon.
        GameObject iconObject = new GameObject(
            "Item Icon",
            typeof(RectTransform),
            typeof(Image)
        );

        iconObject.transform.SetParent(slotObject.transform, false);

        RectTransform iconRect =
            iconObject.GetComponent<RectTransform>();

        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition = new Vector2(0, 8);
        iconRect.sizeDelta = new Vector2(60, 60);

        Image iconImage = iconObject.GetComponent<Image>();

        if (!slot.IsEmpty && slot.item.icon != null)
        {
            iconImage.sprite = slot.item.icon;
            iconImage.enabled = true;
        }
        else
        {
            iconImage.enabled = false;
        }

        // Item name.
        string itemName = slot.IsEmpty
            ? ""
            : slot.item.displayName;

        CreateText(
            slotObject.transform,
            "Item Name",
            itemName,
            new Vector2(0, -30),
            new Vector2(80, 20),
            12
        );

        // Item quantity.
        string quantity = slot.IsEmpty
            ? ""
            : slot.quantity.ToString();

        Text quantityText = CreateText(
            slotObject.transform,
            "Quantity",
            quantity,
            new Vector2(28, 30),
            new Vector2(24, 20),
            15
        );

        quantityText.fontStyle = FontStyle.Bold;
    }

    private Text CreateText(
        Transform parent,
        string objectName,
        string value,
        Vector2 position,
        Vector2 size,
        int fontSize
    )
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(parent, false);

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();

        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>(
            "LegacyRuntime.ttf"
        );
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;

        return text;
    }
}
