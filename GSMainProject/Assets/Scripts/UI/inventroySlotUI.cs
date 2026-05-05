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
            tooltipManager.Hide();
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
            if (!CheckIfFull(itemData.itemType, false))
            {
                mainManager.Instance.UnequipItem(itemData);
            }
            return; 
        }
        if (!CheckIfFull(itemData.itemType, true))
        {
            Debug.Log(itemData.itemName);
            mainManager.Instance.EquipItem(itemData);
        }
    }

    private void HandleRightClick()
    {
        if (itemData.isEquipped)
        if (!CheckIfFull(itemData.itemType, false))
        {
            mainManager.Instance.UnequipItem(itemData);
        }
    }

    private bool CheckIfFull(string itemType, bool equipping)
    {
        if (equipping)
        {
                if (itemType == "Weapon")
                {
                    return mainManager.Instance.equippedWeapons.Count >= 2;
                }
                else if (itemType == "Armor")
                {
                    return mainManager.Instance.equippedArmor.Count >= 1;
                }
                else if (itemType == "Ring")
                {
                    return mainManager.Instance.equippedRings.Count >= 2;
                }
        }
        if (!equipping)
        {
                return mainManager.Instance.inventory.Count >= 20;
        }
        return false;
    }
}

    