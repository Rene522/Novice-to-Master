using System;
using Unity.VisualScripting;
using UnityEngine;

public class PickupItem : Interactable
{
    [SerializeField] public ItemData item;
    
    Hotbar hotbar;
    private Rigidbody rb;

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void Start()
    {
        hotbar = GameObject.Find("Hotbar").GetComponent<Hotbar>();
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log(name + " hit " + collision.collider.name + " on the layer " + LayerMask.LayerToName(collision.collider.gameObject.layer));
        
        if (collision.collider.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            rb.isKinematic = true;
        }
    }
    
    public ItemData GetItem()
    {
        return item;
    }

    public override string GetPromptText()
    {
        return " {key} To pick up " +  item.itemName;
    }

    public override void InteractEffect()
    {
        if (hotbar.AddItem(item))
        {
            Destroy(gameObject);
        }
    }
}
