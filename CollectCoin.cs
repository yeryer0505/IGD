using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectCoin : MonoBehaviour
{


        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
            
            PlayerCoins playerCoins = other.gameObject.GetComponent<PlayerCoins>();
            if (playerCoins != null)
            {
                playerCoins.AddCoin(); // Increment the coin count and update the UI
            }


            // Destroy the coin gameobject
            Destroy(gameObject);

               
            }
        }
    }
