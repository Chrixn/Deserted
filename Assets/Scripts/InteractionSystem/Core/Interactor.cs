using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : NetworkBehaviour
{
    public float interactRange = 3f;
    private InteractPrompt _prompt;

    public override void OnNetworkSpawn()
    {
        // Only the owner needs the prompt, other players' Interactors must not touch the UI
        if (!IsOwner) return;
        _prompt = FindAnyObjectByType<InteractPrompt>();
    }

    private void Update()
    {
        if (!IsOwner || _prompt == null) return;
        // Show the prompt only while we look at something we can interact with
        _prompt.SetVisible(GetLookedAtInteractable() != null);
    }

    // Shoots the ray and returns the interactable we are looking at (or null)
    private IInteractable GetLookedAtInteractable()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null && interactable.canInteract())
            {
                return interactable;
            }
        }
        return null;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        IInteractable interactable = GetLookedAtInteractable();
        if (interactable != null)
        {
            interactable.Interact(this);
        }
    }
}