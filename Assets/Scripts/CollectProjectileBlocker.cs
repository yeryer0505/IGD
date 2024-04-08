using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectProjectileBlocker : MonoBehaviour
{
    public float duration = 10f; // Duration of the effect

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Movement playerScript = other.GetComponent<Movement>();
            if (playerScript != null)
            {
                playerScript.SetUndetectable(true, duration);
            }
            Destroy(gameObject); // Destroy the projectile blocker collectible
        }
    }
}
