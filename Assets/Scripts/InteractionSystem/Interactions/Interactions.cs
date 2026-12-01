using Unity.Netcode;
public class InteractionsInteraction : NetworkBehaviour, IInteractable
{
    private bool _pickedUp = false;

    public ItemSO _Item;
    public int amount = 1;

    public bool canInteract()
    {
        return !_pickedUp;
    }
    public bool Interact(Interactor interactor)
    {
        RequestPickupRpc();
        return true;
    }
    //server checks if object has been picked up already
    [Rpc(SendTo.Server)]
    private void RequestPickupRpc(RpcParams rpcParams = default)
    {
        if (_pickedUp)
        {
            return;
        }
        _pickedUp = true;
        //
        AddInteractionsRpc(new RpcParams
        {
            Send = new RpcSendParams
            {
                Target = RpcTarget.Single(rpcParams.Receive.SenderClientId, RpcTargetUse.Temp)
            }
        });
    }
    //adds object to inventory of correct person
    [Rpc(SendTo.SpecifiedInParams)]
    private void AddInteractionsRpc(RpcParams rpcParams= default)
    {
        //looks for players inventory
        Inventory inventory = FindAnyObjectByType<Inventory>();
        //adds object
        bool addedObject = inventory != null && inventory.AddItem(_Item, amount);
        PickupResultRpc(addedObject);
    }
    //checks if inventory accepted Interactions and removes it (despawn) if it has been accepted
    [Rpc(SendTo.Server)]
    private void PickupResultRpc(bool addedObject)
    {
        if (addedObject == true)
        {
            NetworkObject.Despawn();
        }
        else
        {
            _pickedUp = false;
        }
    }
}
