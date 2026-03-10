using System.Collections.Generic;
using UnityEngine;

public class generateLoot : MonoBehaviour
{
    public List<ItemBase> possibleBases; 

    public void DropLoot() 
{
        ItemBase randomBase = possibleBases[Random.Range(0, possibleBases.Count)];
        lootItem newItem = new lootItem();
        newItem.Generate(randomBase, Random.Range(1, 7));
        
        Debug.Log("You found a " + newItem.itemName + " with " + newItem.totalDamage + " damage!");
        mainManager.Instance.AddToInventory(newItem);
    }
}