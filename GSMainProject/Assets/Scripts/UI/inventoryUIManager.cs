using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class inventoryUIManager : MonoBehaviour
{
    public GameObject slotPrefab;
    public Transform gridParent;

    private void OnEnable()
    {
        // makes this function happenen whenever our inventory is changed
        mainManager.OnInventoryUpdated += RefreshGrid;
    }

    private void OnDisable()
    {
        mainManager.OnInventoryUpdated -= RefreshGrid;
    }

    public void RefreshGrid()
    {
        //clears the inv visually
        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        //repopulates it with the current inventory
        foreach (lootItem item in mainManager.Instance.inventory)
        {
            GameObject newSlot = Instantiate(slotPrefab, gridParent);
            newSlot.GetComponent<inventorySlotUI>().DisplayItem(item);
        }
    }
}