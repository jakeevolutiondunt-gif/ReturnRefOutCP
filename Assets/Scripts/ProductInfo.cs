using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ProductInfo : MonoBehaviour
{
    [Header("Product Info")]
    public string productName;
    public int price;

    [Header("UI")]
    public TMP_Text nameText;
    public TMP_Text priceText;
    public Button buyBtn;

    private ShopManager shopManager;

    public void Init(ShopManager manager)
    {
        shopManager = manager;
        UpdateUI();
        buyBtn.onClick.AddListener(() => shopManager.AddToCart(this));
    }

    public void UpdateUI()
    {
        nameText.text = productName;
        priceText.text = price + " ₽";
    }
}
