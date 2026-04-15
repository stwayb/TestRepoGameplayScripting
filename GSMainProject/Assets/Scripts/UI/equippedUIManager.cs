using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class equippedUIManager : MonoBehaviour
{
    public GameObject slotPrefab;
    public Transform gridParent;
    public string itemType; // "Weapon", "Armor", "Ring", etc.

    private void OnEnable()
    {
        // makes this function happenen whenever our inventory is changed
        mainManager.OnEquipmentUpdated += RefreshGrid;
    }

    private void OnDisable()
    {
        mainManager.OnEquipmentUpdated -= RefreshGrid;
    }

    public void RefreshGrid()
    {
        //clears the equipped items visually
        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        if (itemType == "Weapon")
        {
            foreach (lootItem item in mainManager.Instance.equippedWeapons)
            {
                GameObject newSlot = Instantiate(slotPrefab, gridParent);
                newSlot.GetComponent<inventorySlotUI>().DisplayItem(item);
            }
        }
        else if (itemType == "Armor")
        {
            foreach (lootItem item in mainManager.Instance.equippedArmor)
            {
                GameObject newSlot = Instantiate(slotPrefab, gridParent);
                newSlot.GetComponent<inventorySlotUI>().DisplayItem(item);
            }
        }
        else if (itemType == "Ring")
        {
            foreach (lootItem item in mainManager.Instance.equippedRings)
            {
                GameObject newSlot = Instantiate(slotPrefab, gridParent);
                newSlot.GetComponent<inventorySlotUI>().DisplayItem(item);
            }
        }
    }
}