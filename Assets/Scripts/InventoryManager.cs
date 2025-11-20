using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public List<InventorySlotData> inventory = new List<InventorySlotData>();
    public bool isInventoryFull = false;
    [SerializeField] InventoryUI inventoryUI;
    void Awake()
    {
        if(Instance !=null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }


    public void AddItem(ItemSO newItem)
    {
        
        for (int i = 0; i < inventory.Count; i++)
        {
            if(inventory[i].item == newItem && inventory[i].item.isStackable)
            {
                inventory[i].count++;
                Debug.Log($"Item count is {inventory[i].count}");
                return;
            }
            if(inventory[i].item != newItem && !inventory[i].item.isStackable && inventoryUI.GetMaxInventorySlots() <= inventory.Count)
            {
                Debug.Log("Inventory full");
                isInventoryFull = true;
                return;
            }
        }
       inventory.Add(new InventorySlotData(newItem));
       Debug.Log($"Added item {newItem.name}");
    }

}
