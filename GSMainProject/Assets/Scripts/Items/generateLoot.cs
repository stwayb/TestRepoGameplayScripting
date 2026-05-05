using System.Collections.Generic;
using UnityEngine;

public class generateLoot : MonoBehaviour
{
    public List<ItemBase> possibleBases; 

    public void DropLoot(float ilvl = 1.0f) 
{
        ItemBase randomBase = possibleBases[Random.Range(0, possibleBases.Count)];
        lootItem newItem = new lootItem();
        newItem.Generate(randomBase, Random.Range(1f, 7f)  * ilvl); // Random ilvl between 1 and 6, multiplied by the input ilvl
        
        Debug.Log("You found a " + newItem.itemName + " with " + newItem.totalDamage + " damage!");
        mainManager.Instance.AddToInventory(newItem);
    }
}