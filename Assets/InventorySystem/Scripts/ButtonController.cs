using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    [Header("Inventory Buttons")]
    [SerializeField] private Button addCoinButton;
    [SerializeField] private Button useCoinButton;
    [SerializeField] private Button addPotionButton;
    [SerializeField] private Button usePotionButton;
    [SerializeField] private Button addSwordButton;
    [SerializeField] private Button useSwordButton;

    private void OnEnable()
    {
        // Add listeners
        addCoinButton.onClick.AddListener(OnAddCoin);
        useCoinButton.onClick.AddListener(UseCoin);
        addPotionButton.onClick.AddListener(OnAddPotion);
        usePotionButton.onClick.AddListener(UsePotion);
        addSwordButton.onClick.AddListener(OnAddSword);
        useSwordButton.onClick.AddListener(UseSword);
    }

    private void OnDisable()
    {
        // Remove listeners
        addCoinButton.onClick.RemoveListener(OnAddCoin);
        useCoinButton.onClick.RemoveListener(UseCoin);
        addPotionButton.onClick.RemoveListener(OnAddPotion);
        usePotionButton.onClick.RemoveListener(UsePotion);
        addSwordButton.onClick.RemoveListener(OnAddSword);
        useSwordButton.onClick.RemoveListener(UseSword);
    }

    private void OnAddCoin()
    {
        InventoryManager.Instance.AddCoin();
    }

    private void UseCoin()
    {
        InventoryManager.Instance.UseItem("gold_coin", 5);
    }

    private void OnAddPotion()
    {
        InventoryManager.Instance.AddPotion();
    }

    private void UsePotion()
    {
        InventoryManager.Instance.UseItem("health_potion", 1);
    }

    private void OnAddSword()
    {
        InventoryManager.Instance.AddSword();
    }

    private void UseSword()
    {
        InventoryManager.Instance.UseItem("iron_sword", 1);
    }
}
