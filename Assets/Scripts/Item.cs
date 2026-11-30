using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int ID;
    public new string name;
    public int quantity = 1;

    private TMP_Text quantityText;

    // shop fields
    public int buyPrice = 10;
    [Range(0, 1)]
    public float sellPriceMultiplier = 0.5f; // sell for 50% buy price

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        UpdateQuantityDisplay();
    }

    public int GetSellPrice()
    {
        return Mathf.RoundToInt(buyPrice * sellPriceMultiplier);
    }

    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity -= removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }

    public virtual void ShowPopUp()
    {
        // this method is meant to be overwritten

        Sprite itemIcon = GetComponent<Image>().sprite;
        // or grab the sprite renderer if no image component | we could probably set this at runtime?
        if (ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickup(name, itemIcon);
        }
    }

    public virtual void UseItem()
    {
        // this method is meant to be overwritten

        Debug.Log($"Using item {name}");
    }
}
