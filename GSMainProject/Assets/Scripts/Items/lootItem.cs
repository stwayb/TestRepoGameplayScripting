using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class lootItem
{
public ItemBase baseData;
    public string itemName;
    
    // Item stat rolls
    public float totalDamage; // Base damage
    public float attackSpeed; // Base attack speed
    public bool isEquipped;
    public string itemType; // "Weapon", "Armor", "Ring", etc.


    public void Generate(ItemBase baseToUse, float rarityLevel) {
        baseData = baseToUse;
        itemType = baseData.itemType;
        totalDamage = baseData.damage + (rarityLevel * baseData.damage * 0.1f);

        UpdateName();

    }

    public void UpdateName() 
    {
        // Add rarity prefix at some point (e.g., "Magic", "Rare", "Epic")
        itemName = baseData.baseName;
    }
}