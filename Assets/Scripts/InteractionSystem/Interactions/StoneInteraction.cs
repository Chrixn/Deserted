using UnityEngine;

public class StoneInteraction : MonoBehaviour, IInteractable
{
    private bool _pickedUp = false;
    public bool canInteract()
    {
        throw new System.NotImplementedException();
    }

    public bool Interact(IInteractable interactor)
    {
    }
}
