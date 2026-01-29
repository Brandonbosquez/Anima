using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    // UI elements to update
    public Text gemsCollectedText;
    public Transform heartContainer; // Parent object for the heart images
    public Sprite fullHeartSprite; // Sprite for the full heart image
    public Sprite emptyHeartSprite; // Sprite for the empty heart image

    // Player stats
    public int gemsCollected = 0;

    public bool hasFire = false;
    //public PlayerHealth playerHealth;

    void Start()
    {
        
        InitializeHearts(5); // Assuming default health is 5 hearts
    }

    // Method to update gems collected
    public void UpdateGemsCollected()
    {
        gemsCollected++;
        //UpdateUI();
        UpdateGemsUI();
    }

    public void SetHasFire() { hasFire = true; }

    // Method to subtract gems
    public void SubtractGems(int gemsToSubtract)
    {
        gemsCollected -= gemsToSubtract;
        //UpdateUI();
        UpdateGemsUI();
    }

    // Method to update health UI
    public void UpdateHealthUI(int currentHealth)
    {
        UpdateUI(currentHealth);
    }

    // Method to initialize hearts UI
    private void InitializeHearts(int currentHealth)
    {
        gemsCollectedText.text = "x " + gemsCollected.ToString();

        // Clear existing hearts
        foreach (Transform child in heartContainer)
        {
            Destroy(child.gameObject);
        }

        // Instantiate empty and full hearts based on current health
        for (int i = 0; i < currentHealth; i++)
        {
            GameObject heart = new GameObject("Heart", typeof(RectTransform), typeof(Image));
            heart.transform.SetParent(heartContainer);

            RectTransform heartTransform = heart.GetComponent<RectTransform>();
            heartTransform.anchorMin = new Vector2(0, 0.5f);
            heartTransform.anchorMax = new Vector2(0, 0.5f);
            heartTransform.pivot = new Vector2(0.5f, 0.5f);
            heartTransform.anchoredPosition = new Vector2(i * heartTransform.rect.width, 0);

            Image heartImage = heart.GetComponent<Image>();
            heartImage.sprite = fullHeartSprite;
        }
        for (int i = currentHealth; i < 5; i++) // Assuming maximum health is 5 hearts
        {
            GameObject heart = new GameObject("Heart", typeof(RectTransform), typeof(Image));
            heart.transform.SetParent(heartContainer);

            RectTransform heartTransform = heart.GetComponent<RectTransform>();
            heartTransform.anchorMin = new Vector2(0, 0.5f);
            heartTransform.anchorMax = new Vector2(0, 0.5f);
            heartTransform.pivot = new Vector2(0.5f, 0.5f);
            heartTransform.anchoredPosition = new Vector2(i * heartTransform.rect.width, 0);

            Image heartImage = heart.GetComponent<Image>();
            heartImage.sprite = emptyHeartSprite;
        }
    }

    // Method to update UI elements
    private void UpdateUI(int currentHealth = 5) // Default health is 5 hearts
    {
        gemsCollectedText.text = "x " + gemsCollected.ToString();

        // Update heart UI based on current health
        for (int i = 0; i < heartContainer.childCount; i++)
        {
            Image heartImage = heartContainer.GetChild(i).GetComponent<Image>();
            if (i < currentHealth)
            {
                // Enable full heart image if current health is greater than index
                heartImage.sprite = fullHeartSprite;
            }
            else
            {
                // Set the empty heart sprite if current health is less than or equal to index
                heartImage.sprite = emptyHeartSprite;
            }
        }
    }

    private void UpdateGemsUI()
    {
        gemsCollectedText.text = "x " + gemsCollected.ToString();
    }


}


