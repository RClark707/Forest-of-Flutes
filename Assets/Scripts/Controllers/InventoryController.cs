using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance { get; private set; }

    private ItemDictionary itemDictionary;
    Dictionary<int, int> itemsCountCache = new(); // track item counts by item ID
    public int flutesCount { get; private set; } // track specifically flutes across the game

    private int fluteID = 1;
    private int filthyFluteID = 15;

    public Transform inventorySlotsParent;
    public GameObject slotPrefab;
    public int slotCount;
    public event Action OnInventoryChanged; // even to notify quest system

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            itemDictionary = FindFirstObjectByType<ItemDictionary>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        RebuildItemCounts();
    }

    public void RebuildItemCounts()
    {
        itemsCountCache.Clear();

        foreach (Transform slotTransform in inventorySlotsParent.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.quantity;
                }
            }
        }

        OnInventoryChanged?.Invoke(); // call anything subscribed to this event!
    }

    public Dictionary<int, int> GetItemCounts() => itemsCountCache;

    public bool AddItem(GameObject itemPrefab)
    {
        // get the item script
        Item itemToAdd = itemPrefab.GetComponent<Item>();
        if (itemToAdd == null) return false;

        // Check if we have the same item type in the inventory
        foreach (Transform slotTransform in inventorySlotsParent)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item slotItem = slot.currentItem.GetComponent<Item>();
                if (slotItem != null && slotItem.ID == itemToAdd.ID)
                {
                    // same item, stack them
                    slotItem.AddToStack();
                    //Debug.Log($"The {itemToAdd.name} was added to a stack of {slotItem.quantity} {slotItem.name}s with ID {slotItem.ID}.");
                    if (itemToAdd.ID == fluteID || itemToAdd.ID == filthyFluteID) flutesCount += 1;
                    RebuildItemCounts();
                    return true;
                }
            }
        }

        // look for an empty slot
        foreach (Transform slotTransform in inventorySlotsParent)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                //Debug.Log($"The {itemToAdd.name} started its own stack.");
                if (itemToAdd.ID == fluteID || itemToAdd.ID == filthyFluteID) flutesCount += 1;
                RebuildItemCounts();
                return true;
            }
        }

        Debug.Log("Inventory is full");
        return false;
    }

    // Used by the Save Controller
    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();
        foreach (Transform slotTransform in inventorySlotsParent)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                invData.Add(new InventorySaveData
                {
                    itemID = item.ID,
                    slotIndex = slotTransform.GetSiblingIndex(),
                    quantity = item.quantity
                });
            }
        }

        return invData;
    }

    public GameObject[] GrabInventoryItems()
    {
        List<GameObject> gos = new();

        foreach (Transform slotTransform in inventorySlotsParent)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                gos.Add(slot.currentItem);
            }
        }

        return gos.ToArray();
    }

    // Used by the Save Controller
    public void SetInventoryItems(List<InventorySaveData> invData)
    {
        foreach (Transform slotTransform in inventorySlotsParent)
        {
            Destroy(slotTransform.gameObject);
        }

        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventorySlotsParent);
        }

        foreach (InventorySaveData data in invData)
        {
            if (data.slotIndex < slotCount)
            {
                Slot slot = inventorySlotsParent.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    Item itemComponent = item.GetComponent<Item>();
                    if (itemComponent != null && data.quantity > 1)
                    {
                        itemComponent.quantity = data.quantity;
                        itemComponent.UpdateQuantityDisplay();
                    }

                    slot.currentItem = item;
                }
            }
        }

        RebuildItemCounts();
    }

    public void RemoveItemsFromInventory(int itemID, int amountToRemove)
    {
        foreach (Transform slotTransform in inventorySlotsParent.transform)
        {
            if (amountToRemove <= 0) break;

            Slot slot = slotTransform.GetComponent<Slot>();
            // is there a slot, is there an item, and is it the correct item
            if (slot != null && slot.currentItem != null)
            { // slot?.currentItem?.GetComponent<Item>() is Item item && item.ID == itemID)
                Item slotItem = slot.currentItem.GetComponent<Item>();
                if (slotItem != null && slotItem.ID == itemID)
                {
                    int removed = Mathf.Min(amountToRemove, slotItem.quantity);
                    slotItem.RemoveFromStack(removed);
                    amountToRemove -= removed;

                    if (slotItem.quantity == 0)
                    {
                        Destroy(slot.currentItem);
                        slot.currentItem = null;
                    }
                }
            }
        }

        RebuildItemCounts();
    }

}
