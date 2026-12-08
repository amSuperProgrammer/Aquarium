using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class Interactor : MonoBehaviour
{
    [SerializeField] Transform raycastOrigin;
    [SerializeField] float maxDistance = 5f;
    [SerializeField] LayerMask interactableLayer = -1;
    [SerializeField] InputActionReference interactAction;

    public event Action<string> OnInteractionChanged;

    IInteractable currentInteractable;

    void OnEnable() => interactAction?.action.Enable();
    void OnDisable() => interactAction?.action.Disable();

    void Update()
    {
        Transform origin = raycastOrigin != null ? raycastOrigin : transform;
        IInteractable foundInteractable = null;

        bool pressed = interactAction != null && interactAction.action != null && interactAction.action.WasPressedThisFrame();

        // Если держим подбираемый предмет - E его ставит, больше ничего не интерпретируем
        if (Pickupable.CurrentlyHeld != null)
        {
            if (pressed)
            {
                Pickupable.CurrentlyHeld.PlaceDown();
            }

            if (foundInteractable != currentInteractable)
            {
                currentInteractable = null;
                OnInteractionChanged?.Invoke(null);
            }
            return;
        }

        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, maxDistance, interactableLayer))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                foundInteractable = interactable;
            }
        }

        if (foundInteractable != currentInteractable)
        {
            currentInteractable = foundInteractable;
            OnInteractionChanged?.Invoke(currentInteractable?.InteractionText);
        }

        if (currentInteractable != null && pressed)
        {
            currentInteractable.Interact();
        }
    }
}
