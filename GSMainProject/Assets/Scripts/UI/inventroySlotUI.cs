using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;
using UnityEngine.EventSystems;

public class inventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Image iconImage;
    public lootItem itemData;

    // Call this when the inventory refreshes
    public void DisplayItem(lootItem newItem)
    {
        itemData = newItem;
        iconImage.sprite = itemData.baseData.icon;
        iconImage.enabled = true;
    }

   public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemData != null)
        {
            // Pass 'transform.position' so the tooltip knows where the slot is
            tooltipManager.Show(itemData, transform.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipManager.Hide();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (itemData == null) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            HandleLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            HandleRightClick();
        }
    }

    private void HandleLeftClick()
    {
        if (itemData.isEquipped)
        {
            if (mainManager.Instance.inventory.Count < 20 && mainManager.Instance.equippedItems.Count > 0)
            {
                mainManager.Instance.UnequipItem(itemData);
            }
            return; 
        }
        if (mainManager.Instance.inventory.Count > 0 && mainManager.Instance.equippedItems.Count < 5)
        {
            mainManager.Instance.EquipItem(itemData);
        }
    }

    private void HandleRightClick()
    {
        if (itemData.isEquipped)
        if (mainManager.Instance.inventory.Count < 20 && mainManager.Instance.equippedItems.Count > 0)
        {
            mainManager.Instance.UnequipItem(itemData);
        }
    }
}

    