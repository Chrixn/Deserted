using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Interactor : MonoBehaviour
{
    public float interactRange = 3f;
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        //raycast
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray,out RaycastHit hit,interactRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.canInteract())
            {
                interactable.Interact(this);
            }
        }
    }
}
