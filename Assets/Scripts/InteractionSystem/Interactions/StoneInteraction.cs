using UnityEngine;

public class StoneInteraction : MonoBehaviour, IInteractable
{
    private bool _pickedUp = false;

    public ItemSO stoneItem;
    public int amount = 1;

    public bool canInteract()
    {
        return !_pickedUp;
    }

    public bool Interact(Interactor interactor)
    {
        if (_pickedUp)
            return false;

        Inventory inventory = FindAnyObjectByType<Inventory>();

        if (inventory == null)
            return false;
        //if inventory is full, gameobject doesnt get destroyed
        bool added = inventory.AddItem(stoneItem, amount);
        if (added == false)
        {
            return false;
        }
        _pickedUp = true;
        Destroy(gameObject);

        return true;
    }
}
