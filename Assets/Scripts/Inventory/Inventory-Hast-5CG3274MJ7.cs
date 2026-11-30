using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public ItemSO woodItem;
    public ItemSO stoneItem;
    public GameObject hotbarObj;
    public GameObject inventorySlotParent;
    public GameObject container;

    public Image dragIcon;
    //variables so you cant look or walk around while in inventory
    public PlayerCamera cameraScript;
    public PlayerMovement movementScript;

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotbarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();
    private ItemDropper itemDropper;
    private HeldItem heldItem;
    private ItemSO lastHeld;
    private Slot draggedSlot = null;
    private bool isDragging = false;
    private int capacity = 0;
    private int selectedHotbarSlot = 0;

    //Inventory is closed when the game starts
    void Start()
    {
        container.SetActive(false);
    }
    //methods so you cant look or walk around while in inventory
    public void SetPlayerCamera(PlayerCamera camera)
    {
        cameraScript = camera;
    }
    public void SetPlayerMovement(PlayerMovement movement)
    {
        movementScript = movement;
    }
    // Called by the local player's ItemDropper when it spawns
    public void SetItemDropper(ItemDropper dropper)
    {
        itemDropper = dropper;
    }
    // Called by the local player's HeldItem when it spawns
    public void SetHeldItem(HeldItem held)
    {
        heldItem = held;
    }
    //Hotbarslots selectable with nmbrs 1-6
    private void SelectedHotbarSlot()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            selectedHotbarSlot = 0;
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            selectedHotbarSlot = 1;
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            selectedHotbarSlot = 2;
        }
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            selectedHotbarSlot = 3;
        }
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            selectedHotbarSlot = 4;
        }
        if (Keyboard.current.digit6Key.wasPressedThisFrame)
        {
            selectedHotbarSlot = 5;
        }
    }

    private void Awake()
    {
        inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
        hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<Slot>());

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotbarSlots);
    }
    private void UpdateHotbarSelection()
    {
        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            hotbarSlots[i].SetSelected(i == selectedHotbarSlot);
        }
    }
    //update!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    void Update()
    {
        //selected hotbar slots
        SelectedHotbarSlot();
        UpdateHotbarSelection();
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            container.SetActive(!container.activeInHierarchy);
            //You stop being able to look around as soon as you press tab
            cameraScript.canLook = !container.activeInHierarchy;
            //You stop being able to walk around as soon as you press tab
            movementScript.canMove = !container.activeInHierarchy;
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
            Cursor.visible = !Cursor.visible;
        }
        // Drop the selected item (only when the inventory is closed)
        if (Keyboard.current.qKey.wasPressedThisFrame && !container.activeInHierarchy)
        {
            if (itemDropper == null || cameraScript == null)
            {
                Debug.LogError("Inventory: itemDropper or cameraScript is not set!");
            }
            else
            {
                Slot selectedSlot = GetSelectedHotbarSlot();
                if (selectedSlot.HasItem() && selectedSlot.GetItem().itemPrefab != null)
                {
                    // Drop in front of the camera, not at the UI object's position
                    Transform cam = cameraScript.transform;
                    Vector3 dropPosition = cam.position + cam.forward * 1.5f;

                    itemDropper.DropItem(selectedSlot.GetItem(), dropPosition);
                    selectedSlot.RemoveAmount(1); // RemoveAmount already clears the slot at 0
                }
            }
        }
        // tell the hand what is selected, but only when it changed
        ItemSO selected = GetSelectedHotbarSlot().GetItem();
        if (selected != lastHeld && heldItem != null)
        {
            lastHeld = selected;
            heldItem.SetHeld(selected);
        }
        StartDrag();
        UpdateDragItemPosition();
        EndDrag();
    }
    //
    public Slot GetSelectedHotbarSlot()
    {
        return hotbarSlots[selectedHotbarSlot];
    }
    public bool AddItem(ItemSO itemToAdd, int amount)
    {
        //concat -> try to put items in hotbar first, then inventory slots
        //first check to see if there are available inventory slots
        capacity = 0;
        foreach (Slot slot in hotbarSlots.Concat(inventorySlots))
        {
            if (slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                capacity += itemToAdd.maxStackSize - slot.GetAmount();
            }
            else if (slot.HasItem() == false)
            {
                capacity += itemToAdd.maxStackSize;
            }
        }
        if (capacity < amount)
        {
            Debug.Log("Inventory is full, could not add " + amount + " of " + itemToAdd.itemName);
            return false;
        }
        int remaining = amount;
        //makes stacks
        foreach (Slot slot in hotbarSlots.Concat(inventorySlots))
        {
            if (slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.GetAmount();
                int maxStack = itemToAdd.maxStackSize;

                if (currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.SetItem(itemToAdd, currentAmount + amountToAdd);
                    remaining -= amountToAdd;
                    if (remaining <= 0)
                        return true;
                }
            }
        }
        //fills empty slots
        foreach (Slot slot in hotbarSlots.Concat(inventorySlots))
        {
            if (!slot.HasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
                slot.SetItem(itemToAdd, amountToPlace);
                remaining -= amountToPlace;
                if (remaining <= 0)
                {
                    return true;
                }

            }
        }

        if (remaining > 0)
        {
            Debug.Log("Inventory is full, could not add " + remaining + " of " + itemToAdd.itemName);
        }
        return remaining <= 0;
    }
    public int CountItem(ItemSO item)
    {
        int total = 0;
        foreach (Slot slot in allSlots) // for every slot, foreach goes trough every slot first hotbar and inventory
        {
            if (slot.HasItem() && slot.GetItem() == item) //if slot is not empty and it is that item
            {
                //add items to it
                total += slot.GetAmount();
            }
        }
        //return the total
        return total;
    }
    public void RemoveItem(ItemSO item, int amount)
    {
        int remaining = amount;
        foreach (Slot slot in allSlots)
        {
            if (remaining <= 0)
            {
                //stops loop
                break;
            }
            if (slot.HasItem() && slot.GetItem() == item)
            {
                //chooses the smallest of the two, removes from slot 
                int toRemove = Mathf.Min(remaining, slot.GetAmount());
                slot.RemoveAmount(toRemove);
                remaining -= toRemove;
                //counts how much still needs to go
            }
        }
    }
    public bool TryCraft(Recipe recipe)
    {
        // checks if it is enough
        foreach (Ingredient ingredient in recipe.ingredients)
        {
            if (CountItem(ingredient.item) < ingredient.amount)
            {
                return false;
            }
        }
        // removes ingredients
        foreach (Ingredient ingredient in recipe.ingredients)
        {
            RemoveItem(ingredient.item, ingredient.amount);
        }
        // adds result
        if (!AddItem(recipe.resultItem, recipe.resultAmount))
        {
            //if it doesnt work return the items
            foreach (Ingredient ingredient in recipe.ingredients)
            {
                AddItem(ingredient.item, ingredient.amount);
            }
            return false;
        }
        return true;
    }
    //start drag
    private void StartDrag()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Slot hovered = GetHoveredSlot();
            if (hovered != null && hovered.HasItem())
            {
                draggedSlot = hovered;
                isDragging = true;

                //show drag item
                dragIcon.sprite = hovered.GetItem().icon;
                dragIcon.color = new Color(1, 1, 1, 0.5f);
                dragIcon.enabled = true;
            }
        }
    }
    //end drag
    private void EndDrag()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            Slot hovered = GetHoveredSlot();

            if (hovered != null)
            {
                HandleDrop(draggedSlot, hovered);

                dragIcon.enabled = false;

                draggedSlot = null;
                isDragging = false;
            }
        }
    }
    private Slot GetHoveredSlot()
    {
        foreach (Slot s in allSlots)
        {
            if (s.hovering)
                return s;
        }
        return null;
    }
    private void HandleDrop(Slot from, Slot to)
    {
        if (from == to)
            return;
        //stacking
        if (to.HasItem() && to.GetItem() == from.GetItem())
        {
            int max = to.GetItem().maxStackSize;
            //max stack size -  amount -> how much space left
            int space = max - to.GetAmount();

            if (space > 0)
            {
                int move = Mathf.Min(space, from.GetAmount());

                to.SetItem(to.GetItem(), to.GetAmount() + move);
                from.SetItem(from.GetItem(), from.GetAmount() - move);

                if (from.GetAmount() <= 0)
                    from.ClearSlot();

                return;
            }
        }
        //swapping different items
        if (to.HasItem())
        {
            ItemSO tempItem = to.GetItem();
            int tempAmount = to.GetAmount();

            to.SetItem(from.GetItem(), from.GetAmount());
            from.SetItem(tempItem, tempAmount);
            return;
        }
        //empty slot
        to.SetItem(from.GetItem(), from.GetAmount());
        from.ClearSlot();
    }
    //dragging item around with mouse
    private void UpdateDragItemPosition()
    {
        if (isDragging)
        {
            dragIcon.transform.position = Mouse.current.position.ReadValue();
        }
    }

}