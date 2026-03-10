using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class lootItem
{
public ItemBase baseData;
    public string itemName;
    
    // Item stat rolls
    public float totalDamage; // Base damage + affix bonuses
    public float attackSpeed; // Base attack speed + affix bonuses

    public void Generate(ItemBase baseToUse, int rarityLevel) {
        baseData = baseToUse;
        totalDamage = baseData.damage + (rarityLevel * baseData.damage * 0.1f);

        UpdateName();

    }

    public void UpdateName() 
{
    // Add rarity prefix at some point (e.g., "Magic", "Rare", "Epic")
    itemName = baseData.baseName;
}
}