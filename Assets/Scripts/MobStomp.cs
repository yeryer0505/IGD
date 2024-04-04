using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobStomp : MonoBehaviour
{
    private Rigidbody2D rb;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.transform.tag == "MobHitbox")
        {
            // Make player bounce on collision
            rb = GetComponent<Rigidbody2D>();
            rb.velocity = new Vector2(rb.velocity.x, 16f); 

            collision.gameObject.GetComponent<SpriteRenderer>().color = Color.red; // Change enemy colour when hit
            Destroy(collision.gameObject, (float)0.25); // Destroy enemy after a short delay
        }
    }
}
