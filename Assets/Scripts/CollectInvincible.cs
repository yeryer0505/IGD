using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectInvincible : MonoBehaviour
{
    public float invincibilityDuration = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Movement playerScript = other.GetComponent<Movement>();
            if (playerScript != null)
            {
                playerScript.BecomeInvincible(invincibilityDuration);
            }
            Destroy(gameObject); // Destroy the Invincibility object
        }
    }
}