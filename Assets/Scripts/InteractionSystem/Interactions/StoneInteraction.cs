using UnityEngine;

public class StoneInteraction : MonoBehaviour, IInteractable
{
    private bool _pickedUp = false;
    public bool canInteract()
    {
        return !_pickedUp;
    }

    public bool Interact(Interactor interactor)
    {
        _pickedUp = true;
        Destroy(gameObject);
        return true;
    }
}
