using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TrackingDroneBehavior : MonoBehaviour
{
    public bool HorizontalMovement = false;
    public bool VerticalMovement = false;
    public float moveSpeed = 2f; 
    public float moveDistance = 4f;
    public float attackDelay = 1.5f;

    public TrackingProjectileBehavior projectile;
    public Transform projectileSource;

    private Rigidbody2D rb;
    private float traveledDistance = 0f;
    private bool movingUp = true;
    private bool movingLeft = true;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Fires bullets at constant delay
        InvokeRepeating("RangedAttack", 0f, attackDelay);
    }

    // Update is called once per frame
    void Update()
    {
        if (HorizontalMovement)
        {
            MoveHorizontal();
        }
        if (VerticalMovement)
        {
            MoveVertical();
        }
    }

    // Controls vertical enemy movement
    private void MoveVertical()
    {
        // Move enemy either up or down
        if (movingUp)
            rb.velocity = new Vector2(rb.velocity.x, moveSpeed);
        else if (!movingUp)
            rb.velocity = new Vector2(rb.velocity.x, -moveSpeed);

        // Update total distance travelled
        traveledDistance += moveSpeed * Time.deltaTime;

        // Swap moving direction once target distance reached
        if (traveledDistance > moveDistance)
        {
            movingUp = !movingUp;
            traveledDistance = 0f;
        }
    }

    // Controls horizontal enemy movement
    private void MoveHorizontal()
    {
        if (movingLeft)
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
        else if (!movingLeft)
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);

        traveledDistance += moveSpeed * Time.deltaTime;

        if (traveledDistance > moveDistance)
        {
            movingLeft = !movingLeft;
            traveledDistance = 0f;
        }
    }
    
    // Creates laser bullet projectiles
    private void RangedAttack()
    {
        // Instantiate the projectile GameObject
        GameObject newProjectile = Instantiate(projectile.gameObject, projectileSource.position, transform.rotation);

        // Set the parent of the new projectile to this drone
        newProjectile.transform.parent = transform;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Destroy drone when dashed into
        if (collision.gameObject.tag == "Player")
        {
            Movement playerMovement = collision.gameObject.GetComponent<Movement>();

            if (playerMovement.isDashing)
            {
                gameObject.GetComponent<SpriteRenderer>().color = Color.red; // Change enemy colour when hit
                Destroy(gameObject.GetComponent<Collider2D>()); // Destroy enemy collider so player can dash through
                Destroy(gameObject, (float)0.25); // Destroy enemy after a short delay
            }
        }
    }
}
