using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class mainManager : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;
    public float atkDmg = 10;
    public float atkSpd = 1;
    private float difficultyMultiplier = 1.0f;
    public int Stage = 1;


    public PlayerStats playerStats;
    public PlayerStats enemyStats;

    public List<lootItem> inventory = new List<lootItem>();

    public List<lootItem> equippedWeapons = new List<lootItem>();
    public List<lootItem> equippedArmor = new List<lootItem>();
    public List<lootItem> equippedRings = new List<lootItem>();

    public List<enemyType> possibleEnemies;
    [SerializeField] private Image enemyDisplay;
    [SerializeField] private Sprite fire;
    [SerializeField] private playerAttack attackButton;
    [SerializeField] private PauseMenu pauseMenu;



    public static event Action OnInventoryUpdated;
    public static event Action OnEquipmentUpdated;

    public static mainManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void AddToInventory(lootItem newItem)
    {
        inventory.Add(newItem);
        OnInventoryUpdated?.Invoke(); 
    }

    public void EquipItem(lootItem itemToEquip)
    {
        if (inventory.Contains(itemToEquip))
        {
            itemToEquip.isEquipped = true;
            if (itemToEquip.itemType == "Weapon")
            {
                equippedWeapons.Add(itemToEquip);
            }
            else if (itemToEquip.itemType == "Armor")
            {
                equippedArmor.Add(itemToEquip);
            }
            else if (itemToEquip.itemType == "Ring")
            {
                equippedRings.Add(itemToEquip);
            }
            inventory.Remove(itemToEquip);
            updatePlayerStats();
            OnInventoryUpdated?.Invoke(); 
            OnEquipmentUpdated?.Invoke();
        }
    }

    public void UnequipItem(lootItem itemToUnequip)
    {
        if (equippedWeapons.Contains(itemToUnequip) || equippedArmor.Contains(itemToUnequip) || equippedRings.Contains(itemToUnequip))
        {
            itemToUnequip.isEquipped = false;
            inventory.Add(itemToUnequip);
            if (itemToUnequip.itemType == "Weapon")
            {
                equippedWeapons.Remove(itemToUnequip);
            }
            else if (itemToUnequip.itemType == "Armor")
            {
                equippedArmor.Remove(itemToUnequip);
            }
            else if (itemToUnequip.itemType == "Ring")
            {
                equippedRings.Remove(itemToUnequip);
            }
            updatePlayerStats();
            OnInventoryUpdated?.Invoke(); 
            OnEquipmentUpdated?.Invoke();
        }
    }

    public void DefeatEnemy()
    {
        if (inventory.Count < 20)
        {
            FindAnyObjectByType<generateLoot>().DropLoot(difficultyMultiplier);
        }
        Stage++;
        difficultyMultiplier += 0.1f;

        if (Stage > 10)
        {
            pauseMenu.winMenuDisplay();
            return;
        }
        else if( Stage == 5)
        {
            attackButton.aText.text = "Rest";
            enemyStats.setName("Rest Area");
            if (enemyDisplay != null)
            {
                Image img = enemyDisplay.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = fire;
                }
            }
        }
        else
        {
            enemyType randomEnemy = possibleEnemies[UnityEngine.Random.Range(0, possibleEnemies.Count)];
            enemyStats.setMaxHealth(randomEnemy.health * difficultyMultiplier);
            enemyStats.setShield(randomEnemy.shield * difficultyMultiplier);
            enemyStats.setName(randomEnemy.enemyName);
            if (enemyDisplay != null)
            {
                Image img = enemyDisplay.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = randomEnemy.enemyIcon;
                }
            }
            enemyStats.currentHealth = enemyStats.maxHealth;
        }
        
    }

    public void updatePlayerStats()
    {
        // base stats
        health = 100;
        atkDmg = 10;
        atkSpd = 1;

        foreach (lootItem item in equippedWeapons)
        {
            atkDmg += item.totalDamage;
            atkSpd += item.attackSpeed;
        }
        foreach (lootItem item in equippedArmor)
        {
            atkDmg += item.totalDamage;
            atkSpd += item.attackSpeed;
        }
        foreach (lootItem item in equippedRings)
        {
            atkDmg += item.totalDamage;
            atkSpd += item.attackSpeed;
        }

        playerStats.setMaxHealth(maxHealth);
        playerStats.setAttack(atkDmg);
    }



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (inventory.Count < 20)
            {
                FindAnyObjectByType<generateLoot>().DropLoot();
            } 
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            equippedWeapons = new List<lootItem>();
            equippedArmor = new List<lootItem>();
            equippedRings = new List<lootItem>();
            inventory = new List<lootItem>();

            updatePlayerStats();
            playerStats.shield.setShield(0);


            enemyStats.currentHealth = enemyStats.maxHealth;
            enemyStats.health.setHealth(enemyStats.currentHealth);
            enemyStats.shield.setShield(0);


            OnInventoryUpdated?.Invoke(); 
            OnEquipmentUpdated?.Invoke();
        }
    }
}