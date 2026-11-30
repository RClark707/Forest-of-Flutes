using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefabs;
    private Dictionary<int, GameObject> itemDictionary = new();

    private void Awake()
    {
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            if (itemPrefabs[i] != null)
            {
                itemPrefabs[i].ID = i + 1;
            }
        }

        foreach (Item item in itemPrefabs)
        {
            itemDictionary[item.ID] = item.gameObject;
            //Debug.Log($"{item.name} has ID {item.ID}");
        }

        //CheckAllItemIDs();
    }

    public GameObject GetItemPrefab(int itemID)
    {
        itemDictionary.TryGetValue(itemID, out GameObject prefab);

        if (prefab == null)
        {
            Debug.LogWarning($"Item with ID {itemID} not found in dictionary");
        }

        return prefab;
    }

    // For debugging
    public void CheckAllItemIDs()
    {
        GameObject[] allItems = GameObject.FindGameObjectsWithTag("Item");

        foreach (GameObject go in allItems)
        {
            if (go.TryGetComponent(out Item i) && i != null)
            {
                // Debug.Log($"({go.name}) The {i.name} has ID {i.ID}.");
                Debug.Log($"{i.name} thinks it has ID {i.ID}, which means it should be a {GetItemPrefab(i.ID).GetComponent<Item>().name}");
            }
        }
    }


}
