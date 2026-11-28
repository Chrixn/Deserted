using Unity.Netcode;
using UnityEngine;

public class ItemDropper : NetworkBehaviour
{
    public ItemSO[] availableItems;

    public override void OnNetworkSpawn()
    {
        // Only the owner (the local player) registers with the inventory UI
        if (!IsOwner) return;
        FindAnyObjectByType<Inventory>().SetItemDropper(this);
    }
    public void DropItem(ItemSO item, Vector3 dropPosition)
    {
        DropItemServerRpc(item.name, dropPosition);

    }
    [Rpc(SendTo.Server)]
    private void DropItemServerRpc(string itemName, Vector3 dropPosition)
    {
        foreach (ItemSO availableItem in availableItems)
        {
            if (availableItem.name == itemName)
            {
                if (availableItem.itemPrefab == null) return;

                GameObject droppedObject = Instantiate(
                    availableItem.itemPrefab,
                    dropPosition,
                    Quaternion.identity
                );

                NetworkObject networkObject = droppedObject.GetComponent<NetworkObject>();
                if (networkObject != null)
                {
                    networkObject.Spawn();
                }

                break;
            }
        }
    }
}