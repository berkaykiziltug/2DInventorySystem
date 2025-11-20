using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public Sprite sprite;
    public int attack;
    public int defence;
    public int hp;

    public ItemCategory category;
    public bool isStackable;

}

    public enum ItemCategory
    {
        Helmet,
        Chest,
        Weapon,
        Potion,
        CraftingItem,
        Other
    }


