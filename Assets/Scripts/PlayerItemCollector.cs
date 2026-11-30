using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;
    private GameObject lastCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryController = FindFirstObjectByType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item") && collision.gameObject != lastCollider)
        {
            lastCollider = collision.gameObject;
            Item item = collision.GetComponent<Item>();
            if (item != null)
            {
                //Debug.Log($"Picked up a {item.name} with ID {item.ID}");

                bool itemAdded = inventoryController.AddItem(collision.gameObject);
                if (itemAdded)
                {
                    SoundEffectManager.Play("ItemPickup");
                    item.ShowPopUp();
                    Destroy(collision.gameObject);
                }
            }
        }
    }
}
