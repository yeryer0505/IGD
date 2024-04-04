using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobBehavior : MonoBehaviour
{
    public float speed = 4f;
    public float distance = 8f;

    private Rigidbody2D rb;
    private float traveledDistance = 0f;
    private bool movingLeft = true;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    // Controls enemy movement
    private void Move()
    {
        // Move enemy either left or right
        if (movingLeft)
            rb.velocity = new Vector2(-speed, rb.velocity.y);
        else if (!movingLeft)
            rb.velocity = new Vector2(speed, rb.velocity.y);

        // Update total distance travelled
        traveledDistance += speed * Time.deltaTime;

        // Swap moving direction once target distance reached
        if (traveledDistance > distance)
        {
            FlipSprite();
            movingLeft = !movingLeft;
            traveledDistance = 0f;
        }
    }

    // Flips the sprite facing
    private void FlipSprite()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
}
