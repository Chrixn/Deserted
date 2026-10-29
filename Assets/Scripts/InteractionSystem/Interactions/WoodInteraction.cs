using UnityEngine;

public class WoodInteraction : MonoBehaviour, IInteractable
{
    private bool _pickedUp = false;
    public bool canInteract()
    {
        //! voor het omdraaien van de true or false
        return !_pickedUp;
    }

    public bool Interact(Interactor interactor)
    {
        _pickedUp = true;
        Destroy(gameObject);
        return true;
    }
}
