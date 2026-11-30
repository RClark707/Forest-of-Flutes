using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null; // closest interactable
    public SpriteRenderer interactionIcon;

    public Sprite[] icons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionIcon.gameObject.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            interactableInRange?.Interact();
            if (interactableInRange != null && !interactableInRange.CanInteract())
            {
                interactionIcon.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())
        {
            interactableInRange = interactable;

            if (collision.TryGetComponent(out NPC npc))
            {
                interactionIcon.sprite = icons[0];
            }
            else if (collision.TryGetComponent(out Cutscene cutscene))
            {
                interactionIcon.sprite = icons[1];
            }
            else if (collision.TryGetComponent(out Chest chest))
            {
                interactionIcon.sprite = icons[2];
            }

            interactionIcon.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // are we leaving the closest interactable?
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)
        {
            interactableInRange = null;
            interactionIcon.gameObject.SetActive(false);
        }
    }
}
