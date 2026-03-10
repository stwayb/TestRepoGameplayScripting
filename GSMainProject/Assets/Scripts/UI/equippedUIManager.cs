using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class equippedUIManager : MonoBehaviour
{
    public GameObject slotPrefab;
    public Transform gridParent;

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

        //repopulates it with the current Equipped items
        foreach (lootItem item in mainManager.Instance.equippedItems)
        {
            GameObject newSlot = Instantiate(slotPrefab, gridParent);
            newSlot.GetComponent<inventorySlotUI>().DisplayItem(item);
        }
    }
}