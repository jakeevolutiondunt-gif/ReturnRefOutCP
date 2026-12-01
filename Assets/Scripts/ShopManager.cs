using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class ShopManager : MonoBehaviour
{
    [Header("Product in magazine")]
    public List<ProductInfo> shopProducts = new List<ProductInfo>();

    [Header("UI cart & control")]
    public TMP_Text cartDisplayText;
    public Button nextDayButton;
    
    private List<ProductInfo> cart = new List<ProductInfo>();

    private void Start()
    {
        foreach (ProductInfo item in shopProducts)
        {
            item.Init(this);
        }

        nextDayButton.onClick.AddListener(OnNextDayClicked);
        UpdateCartUI();
    }
    public void AddToCart(ProductInfo product)
    {
        cart.Add(product);
        UpdateCartUI();
    }

    public void OnNextDayClicked()
    {
        for (int i = 0; i < shopProducts.Count; i++)
        {
            DoublePrice(ref shopProducts[i].price);
            shopProducts[i].UpdateUI();
        }

        UpdateCartUI();
    }

    private void DoublePrice(ref int currentPrice)
    {
        currentPrice *= 2;
    }

    private void UpdateCartUI()
    {
        if (cart.Count == 0)
        {
            cartDisplayText.text = "Корзина пуста";
            return;
        }

        string display = "<b>Корзина:</b>\n";

        foreach (ProductInfo item in cart)
        {
            display += $"{item.productName} — {item.price} ₽\n";
            Debug.Log(item.price);
        }

        int totalSum = CalculateTotalSum();

        display += $"\n<b>Итого: {totalSum} ₽</b>";
        Debug.Log($"Итоговая сумма: {totalSum}");

        cartDisplayText.text = display;
    }

    private int CalculateTotalSum()
    {
        int sum = 0;
        foreach (ProductInfo item in cart)
        {
            sum += item.price;
        }
        return sum;
    }
}
