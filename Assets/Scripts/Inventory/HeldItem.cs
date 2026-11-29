using Unity.Netcode;
using UnityEngine;

public class HeldItem : NetworkBehaviour
{
    public Transform handSlot;
    public ItemSO[] availableItems; // this list is the same as the one in ItemDropper
    private GameObject currentItem; // the model that is in the player's hand right now
    private Transform cameraSlot;   // the owner sees the item on the camera instead of the hand

    // -1 means nothing in hand, only the owner may write, everyone can read it
    private NetworkVariable<int> heldIndex = new NetworkVariable<int>(
        -1,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    public override void OnNetworkSpawn()
    {
        // runs on every client whenever the value changes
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

        // the owner holds the item on the camera, so it does not move with the arm animation
        cameraSlot = FindChildByName(transform, "PlayerCam");
        if (cameraSlot == null)
        {
            Debug.LogError("HeldItem: could not find PlayerCam");
        }

        // players who join late must also see what is already held
        Show(heldIndex.Value);

        // only the owner reports to the inventory
        if (IsOwner)
        {
            FindAnyObjectByType<Inventory>().SetHeldItem(this);
        }
    }

    // called by the inventory, only by the owner
    public void SetHeld(ItemSO item)
    {
        // IndexOf gives -1 when item is null or not in the list
        heldIndex.Value = System.Array.IndexOf(availableItems, item);
    }

    private void Show(int index)
    {
        // remove the item that was in the hand
        if (currentItem != null)
        {
            Destroy(currentItem);
        }
        // -1 means nothing in the hand
        if (index < 0)
        {
            return;
        }

        ItemSO item = availableItems[index];

        // a real item was selected, but it has no model for the hand
        if (item.handItemPrefab == null)
        {
            Debug.Log("Show: no handItemPrefab for " + item.itemName);
            return;
        }

        if (IsOwner && cameraSlot != null)
        {
            // first person: the item hangs on the camera
            currentItem = Instantiate(item.handItemPrefab, cameraSlot);
            currentItem.transform.localPosition = item.viewPosition;
            currentItem.transform.localRotation = Quaternion.Euler(item.viewRotation);
            currentItem.transform.localScale = item.handItemPrefab.transform.localScale * item.viewScale;
        }
        else
        {
            // other players see the item in the hand of the model
            currentItem = Instantiate(item.handItemPrefab, handSlot);
            // the prefab root still has its old scene position, so put it on the bone
            currentItem.transform.localPosition = Vector3.zero;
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
    }

    // finds the child with this name anywhere below the given parent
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