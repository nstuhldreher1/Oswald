using System.Collections.Generic;
using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
    private readonly HashSet<Collider2D> interactablesInRange = new HashSet<Collider2D>();
    private IInteractable interactableInRange = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public void OnInteract()
    {
        interactableInRange?.Interact();
    }

    private void Update()
    {
        UpdateClosestInteractable();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IInteractable>(out _))
        {
            interactablesInRange.Add(collision);
            UpdateClosestInteractable();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (interactablesInRange.Remove(collision))
        {
            UpdateClosestInteractable();
        }
    }

    private void UpdateClosestInteractable()
    {
        // If the selected interactable became temporarily unavailable, keep it selected.
        // NPC dialogue uses this state to consume subsequent E presses for NextLine/EndDialogue.
        if (interactableInRange != null)
        {
            foreach (Collider2D collider in interactablesInRange)
            {
                if (collider != null &&
                    collider.TryGetComponent<IInteractable>(out IInteractable current) &&
                    current == interactableInRange)
                {
                    if (!current.CanInteract())
                    {
                        current.toggleInteractablePopup(false);
                        return;
                    }
                    break;
                }
            }
        }

        IInteractable closest = null;
        float closestDistanceSqr = float.MaxValue;

        interactablesInRange.RemoveWhere(collider => collider == null);

        foreach (Collider2D collider in interactablesInRange)
        {
            if (!collider.TryGetComponent<IInteractable>(out IInteractable interactable))
                continue;

            if (!interactable.CanInteract())
                continue;

            Vector2 closestPoint = collider.ClosestPoint(transform.position);
            float distanceSqr = ((Vector2)transform.position - closestPoint).sqrMagnitude;

            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                closest = interactable;
            }
        }

        if (closest == interactableInRange)
        {
            interactableInRange?.toggleInteractablePopup(true);
            return;
        }

        interactableInRange?.toggleInteractablePopup(false);
        interactableInRange = closest;
        interactableInRange?.toggleInteractablePopup(true);
    }
}
