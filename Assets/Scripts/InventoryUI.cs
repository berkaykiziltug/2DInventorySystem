using MoreMountains.Feedbacks;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventory;
    [SerializeField] GameObject inventorySlotsGrid;

    private int maxInventorySlots = 20;
    InventorySlotUI[] inventorySlots;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventorySlots = inventorySlotsGrid.GetComponentsInChildren<InventorySlotUI>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            bool inventoryVisible = inventory.activeInHierarchy;

            inventory.SetActive(!inventoryVisible);
            if (!inventoryVisible)
            {
                InventoryOpened();
            }
        }
    }

    private void InventoryOpened()
    {
        var items = InventoryManager.Instance.inventory;
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            bool isEmpty = i >= items.Count;
            inventorySlots[i].Initialize(isEmpty? null : items[i]);
        }
    }

    public int GetMaxInventorySlots()
    {
        return maxInventorySlots;
    }
}
