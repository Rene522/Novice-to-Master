using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using StarterAssets;
using TMPro;

public class Hotbar : MonoBehaviour
{
    [SerializeField] GameObject[] highlights;
    [SerializeField] Image[] slotIcons;
    [SerializeField] TMP_Text[] SlotNames;
    [SerializeField] Transform hand;
    [SerializeField] StarterAssetsInputs inputs;

    InputActionMap inventoryInputs;
    InputAction[] hotkeys;

    int selectedSlot;
    public bool isSelected = false;

    ItemData[] items;
    GameObject selectedItem;
    InputAction drop;
    
    private void Awake()
    {
        inventoryInputs = inputs.GetComponent<PlayerInput>().actions.FindActionMap("Inventory");

        hotkeys = new InputAction[]
        {
            inventoryInputs.FindAction("Slot 1"),
            inventoryInputs.FindAction("Slot 2"),
            inventoryInputs.FindAction("Slot 3"),
            inventoryInputs.FindAction("Slot 4")
        };

        items = new ItemData[hotkeys.Length];

        drop = inventoryInputs.FindAction("Drop");

    }
    
    void Start()
    {
        for (int i = 0; i < hotkeys.Length; i++)
        {
            SlotIcon(i);
        }

        //for now it makes sure the correct highlight its showing when the game begins
        UpdateHighlighted();
    }

    void Update()
    {
        //checks input methods
        NumberKeys();
        ScrollWheel();
        DropHeld();
    }


    void NumberKeys()
    {
        Keyboard keybored = Keyboard.current;

        //if no number key pressed it leaves the function
        if (keybored == null) return;

        //loop that checks if each hotkey has been pressed
        for (int i = 0; i < hotkeys.Length; i++)
        {
            if (hotkeys[i].WasPressedThisFrame())
            {
                Select(i);
            }
        }

    }

    void ScrollWheel()
    {
        float scroll = inputs.inventoryScroll;
        inputs.InventoryScrollInput(0f);

        //Debug.Log(scroll);
        if (scroll > 0f) //moves the selected slot to the previous slot //scroll up
        {
            Select(selectedSlot - 1);

        }
        else if (scroll < 0f) //moves the selected slot to the next slot //scroll down
        {
            Select(selectedSlot + 1);
        }
    }

    void Select(int slot)
    {
        //selects the slot
        slot =  (slot + (highlights.Length)) % highlights.Length;

        if (isSelected && slot == selectedSlot)
        {
            isSelected = false;
        }
        else
        {
            selectedSlot = slot;
            isSelected = true;
        }
        
        UpdateHighlighted();

    }

    void UpdateHighlighted()
    {
        //changes what slot is highlighted
        for (int i = 0; i < highlights.Length; i++)
        {
            highlights[i].SetActive(isSelected && i == selectedSlot);
        }

        UpdateHeld();
    }
    
    public bool AddItem(ItemData item)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                items[i] = item;
                UpdateHighlighted();
                SlotIcon(i);
                return true;
            }
        }

        return false;
    }

    public ItemData GetSelectedItem()
    {
        if (!isSelected)
        {
            return null;
        }

        return items[selectedSlot];
    }

    public void SetHeldItemActive(bool isActive)
    {
        if (selectedItem)
        {
            selectedItem.SetActive(isActive);
        }
    }

    void SlotIcon(int slot)
    {
        bool hasItem = items[slot];
        slotIcons[slot].enabled = hasItem;
        slotIcons[slot].sprite = hasItem ? items[slot].icon : null;

    }

    void UpdateHeld()
    {
        if (hand != null)
        {
            Destroy(selectedItem);
        }

        for (int i = 0; i < SlotNames.Length; i++)
        {
            SlotNames[i].text = "";
        }
        
        if (!isSelected)
        {
            return;
        }
        
        ItemData item = items[selectedSlot];
        if (item == null || item.held == null)
        {
            return;
        }

        SlotNames[selectedSlot].text = items[selectedSlot].name;
        selectedItem = Instantiate(item.held, hand);
        //selectedItem.transform.localPosition = Vector3.zero;
        //selectedItem.transform.localRotation = Quaternion.identity;

    }

    void DropHeld()
    {
        if (drop == null)
        {
            return;
        }
        if (drop.WasPressedThisFrame())
        {
            Debug.Log("Dropping " + selectedItem.name);
            Dropping();
        }
    }
    
    void Dropping()
    {
        if (!isSelected)
        {
            return;
        }

        ItemData item = items[selectedSlot];
        //Transform cam = hand.transform;
        Vector3 pos = hand.position + hand.forward * 0.5f + Vector3.up * 0.2f;
    
        GameObject droppedItem = Instantiate(item.worldObject, pos, Quaternion.identity);
    
        Rigidbody rb = droppedItem.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(hand.forward * 3f, ForceMode.Impulse);
        }
    
        //Clear and refresh
        items[selectedSlot] = null;
        SlotIcon(selectedSlot);
        UpdateHeld();

    }
    private void OnEnable()
    {
        inputs.InventoryScrollInput(0f);
        inventoryInputs.Enable();
    }

    private void OnDisable()
    {
        inventoryInputs.Disable();
    }

    public void RemoveSelectedItem()
    {
        if (!isSelected)
            return;

        items[selectedSlot] = null;

        SlotIcon(selectedSlot);
        UpdateHeld();
    }

}
