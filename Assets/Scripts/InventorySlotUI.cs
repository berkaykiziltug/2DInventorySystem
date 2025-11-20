using UnityEngine.UI;
using UnityEngine;
using TMPro;
public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text stackText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize(InventorySlotData newSlot)
    {
        icon.gameObject.SetActive(newSlot!= null);
        if(newSlot == null) return;
        icon.sprite = newSlot.item.sprite;
        stackText.text = newSlot.count.ToString();
        stackText.gameObject.SetActive(newSlot.count > 1);
    }
    
}
