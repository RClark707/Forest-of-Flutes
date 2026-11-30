using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool isOpened { get; private set; }
    public string chestID { get; private set; }
    public GameObject itemPrefab;
    public Sprite openedSprite;

    public float minDropDistance = 1.0f;
    public float maxDropDistance = 1.5f;
    public enum DropDirection { Sphere, Left, Right, Up, Down }
    public DropDirection dropDirection = DropDirection.Sphere;

    public int dropChance = 100;

    public bool isLocked = false;
    public int keyItemID;


    void Start()
    {
        chestID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }


    public bool CanInteract()
    {
        return !isOpened;
    }

    public void Interact()
    {
        if (!CanInteract()) return;

        // open our chest!
        OpenChest();
    }

    private void OpenChest()
    {
        // if we are locked, we cannot have already been opened, so we check for the key
        if (isLocked)
        {
            Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();

            if (itemCounts.TryGetValue(keyItemID, out _))
            {
                isLocked = false;
            }
            else
            {
                SoundEffectManager.Play("Locked");
                return;
            }
        }

        // set opened
        SetOpened(true);
        // SoundEffectManager.Play("ObjectInteract", true);

        if (dropChance >= Random.Range(0, 100))
        {
            // drop item
            if (itemPrefab != null)
            {
                Vector2 dropOffset = Vector2.zero;
                Vector3 dropPosition = transform.position;

                switch (dropDirection)
                {
                    case DropDirection.Sphere:
                        // Find Random drop position centered on the chest
                        dropOffset = Random.insideUnitCircle.normalized * Random.Range(minDropDistance, maxDropDistance);
                        break;
                    case DropDirection.Left:
                        dropOffset = Vector2.left;
                        break;
                    case DropDirection.Right:
                        dropOffset = Vector2.right;
                        break;
                    case DropDirection.Up:
                        dropOffset = Vector2.up;
                        break;
                    case DropDirection.Down:
                        dropOffset = Vector2.down;
                        break;
                }

                dropPosition.x += dropOffset.x;
                dropPosition.y += dropOffset.y;

                // Drop the item
                GameObject droppedItem = Instantiate(itemPrefab, dropPosition, Quaternion.identity);
                droppedItem.GetComponent<BounceEffect>().StartBounce();
            }
        }

    }

    public void SetOpened(bool opened)
    {
        // this assignment gets completed regardless!
        if (isOpened = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedSprite;
        }
    }
}
