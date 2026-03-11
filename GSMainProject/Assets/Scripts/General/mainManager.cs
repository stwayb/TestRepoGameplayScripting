using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem.Composites;
using UnityEngine.SceneManagement;

public class mainManager : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;
    public float atkDmg = 10;
    public float atkSpd = 1;

    public PlayerStats playerStats;
    public PlayerStats enemyStats;

    public List<lootItem> inventory = new List<lootItem>();

    public List<lootItem> equippedItems = new List<lootItem>();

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
            equippedItems.Add(itemToEquip);
            inventory.Remove(itemToEquip);
            updatePlayerStats();
            OnInventoryUpdated?.Invoke(); 
            OnEquipmentUpdated?.Invoke();
        }
    }

    public void updatePlayerStats()
    {
        // base stats
        health = 100;
        atkDmg = 10;
        atkSpd = 1;

        foreach (lootItem item in equippedItems)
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
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (inventory.Count > 0 && equippedItems.Count < 5)
            {
                EquipItem(inventory[0]);
            }
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            foreach (lootItem item in inventory)
            {
                Debug.Log("Inventory Item: " + item.itemName);
            }
        }


        if (Input.GetKeyDown(KeyCode.R))
        {
            equippedItems = new List<lootItem>();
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