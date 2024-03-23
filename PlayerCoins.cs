using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public int coins = 0; // Initializes the coin count        
    public TextMeshProUGUI CoinCounterText; // References the Text UI element

    // public Method to add a coin and update the UI
    public void AddCoin()
    {
        coins++; // Increment the coin count by 1 each time a coin is collected
        if (CoinCounterText != null)
        {
            CoinCounterText.text = "Score:" +coins; // Update UI text in game window
        }
    }
}