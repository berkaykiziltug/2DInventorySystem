using MoreMountains.Feedbacks;
using UnityEngine;

public class ItemDispenser : MonoBehaviour
{
    [SerializeField] private ItemSO[] itemsToGive;
    [SerializeField] InventoryUI inventoryUI;
    [SerializeField] private MMF_Player feedbackPlayer;
    private InventorySlotUI[] inventorySlotsLength;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(InventoryManager.Instance.isInventoryFull) return;
        if (Input.GetKeyDown(KeyCode.K))
        {   
            feedbackPlayer.PlayFeedbacks();
            var randomItem = itemsToGive[Random.Range(0, itemsToGive.Length)];
            Debug.Log($"Dispensing item {randomItem}");
            InventoryManager.Instance.AddItem(randomItem);
        }
    }
}
