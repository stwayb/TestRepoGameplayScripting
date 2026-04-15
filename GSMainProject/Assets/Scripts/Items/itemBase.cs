using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBase", menuName = "Items/Item Base")]
public class ItemBase : ScriptableObject 
{
    public string baseName;
    public float damage;
    public float attackSpeed;
    public float itemLevel;
    public string itemType; // "Weapon", "Armor", "Ring", etc.
    public Sprite icon; 
}