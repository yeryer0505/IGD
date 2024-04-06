using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectSpeedBoost : MonoBehaviour
{
    public float boostDuration = 20f; // Duration of the speed boost

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Movement playerMovement = other.GetComponent<Movement>();
            if (playerMovement != null)
            {
                //playerMovement.ApplySpeedBoost(boostDuration);
            }
            Destroy(gameObject); // Destroy the speed boost object
        }
    }
}
