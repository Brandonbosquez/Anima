using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5; // Maximum health of the player
    public int currentHealth; // Current health of the player

    public UIHandler uiHandler; // Reference to the UIHandler script

    void Start()
    {
        currentHealth = maxHealth; // Initialize current health to max health
    }

    // Method to make the player take damage
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            currentHealth = 0; // Ensure health doesn't go below 0
        }
        uiHandler.UpdateHealthUI(currentHealth); // Update UI in UIHandler script
    }

    // Method to heal the player
    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth; // Ensure health doesn't go above maxHealth
        }
        uiHandler.UpdateHealthUI(currentHealth); // Update UI in UIHandler script
    }
}