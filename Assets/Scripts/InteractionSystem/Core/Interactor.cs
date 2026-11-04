using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
public class Interactor : MonoBehaviour
{
    public float interactRange = 3f;
    public void OnInteract(InputAction.CallbackContext context)
    {
        //als de button gepressed word
        if (!context.performed) return;
        //raycast voor lijn te schieten uit char om te checken als er iets voor hem is
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray,out RaycastHit hit,interactRange))
        {
            //object
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.canInteract()==true)
            {
                interactable.Interact(this);
            }
        }
    }
}
