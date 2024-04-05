using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobInteractions : MonoBehaviour
{
    private Rigidbody2D rb;
    Movement playerMovement;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<Movement>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Destroy enemies when hitbox is landed on
        if (collision.collider.gameObject.transform.tag == "MobHitbox")
        {
            // Make player bounce on collision
            rb = GetComponent<Rigidbody2D>();
            rb.velocity = new Vector2(rb.velocity.x, 16f);

            collision.gameObject.GetComponent<SpriteRenderer>().color = Color.red; // Change enemy colour when hit
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), collision.collider, true); // Disable enemy collisions
            Destroy(collision.gameObject, (float)0.25); // Destroy enemy after a short delay
        }

        // Destroy enemy when player dashes into it
        if (collision.gameObject.tag == "Mob" && playerMovement.isDashing)
        {
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), collision.collider, true);
            collision.gameObject.GetComponent<SpriteRenderer>().color = Color.red;
            Destroy(collision.gameObject, (float)0.25);
        }
    }
}
