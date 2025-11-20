using UnityEngine;

public class InventorySlotData 
{
    public ItemSO item;
    public int count;

    public InventorySlotData(ItemSO item)
    {
      this.item = item;
      count = 1;
    }

    public ItemSO GetItem()
    {
        if(item!= null)
        {
            return item;    
        }
        return null;
    } 
}
