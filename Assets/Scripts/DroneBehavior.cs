using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DroneBehavior : MonoBehaviour
{
    public bool HorizontalMovement = false;
    public bool VerticalMovement = false;
    public float moveSpeed = 3f; 
    public float moveDistance = 6f;
    public float attackDelay = 1f;

    public ProjectileBehavior projectile;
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
}
