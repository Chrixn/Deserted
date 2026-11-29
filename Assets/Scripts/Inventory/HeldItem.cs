using Unity.Netcode;
using UnityEngine;

public class HeldItem : NetworkBehaviour
{
    public Transform handSlot;
    public ItemSO[] availableItems; //this item is going to be the same as the itemDropper
    private GameObject currentItem; //the model that's in the players hand rn

    //-1 means nothing in hand only the owner may write everyone can read it
    private NetworkVariable<int> heldIndex = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    public override void OnNetworkSpawn()
    {
        //runs on every client whenever the value changes
        heldIndex.OnValueChanged += (oldValue, newValue) => Show(newValue);

        // if the slot was not set in the Inspector, look for the hand bone by name
        if (handSlot == null)
        {
            handSlot = FindChildByName(transform, "B-handProp.R");
            if (handSlot == null)
            {
                Debug.LogError("HeldItem: could not find B-handProp.R");
            }
        }

        //players who join late must alos see what is already held
        Show(heldIndex.Value);

        //only the owner reposrts to the inventory
        if (IsOwner)
        {
            FindAnyObjectByType<Inventory>().SetHeldItem(this);
        }
    }
    //called by theinventory by only the owner
    public void SetHeld(ItemSO item)
    {
        //index of gives -1 when item is null or nut in the list
        heldIndex.Value = System.Array.IndexOf(availableItems, item);

    }
    private void Show(int index)
    {
        Debug.Log("Show called with index " + index + ", handSlot = " + (handSlot != null ? handSlot.name : "NULL"));
        //removethe item that was in the hand
        if (currentItem != null)
        {
            Destroy(currentItem);
        }
        if (index < 0 || availableItems[index].handItemPrefab  == null)
        {
            Debug.Log("Show: no handItemPrefab for this item");
            return;
        }
        // the held item is only for show: remove colliders and rigidbodies so it can't push the player
        foreach (Collider col in currentItem.GetComponentsInChildren<Collider>())
        {
            Destroy(col);
        }
        foreach (Rigidbody body in currentItem.GetComponentsInChildren<Rigidbody>())
        {
            Destroy(body);
        }

        //spawn the new item as a child of the end slot
        currentItem = Instantiate(availableItems[index].handItemPrefab, handSlot);
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;
    }
    //finds the child with this name anywhere below the given parent
    private Transform FindChildByName(Transform parent, string childName)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == childName)
            {
                return child;
            }
        }
        return null;
    }
}
