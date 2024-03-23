using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobBehavior : MonoBehaviour
{
    public float speed = 4f;
    public float distance = 6f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private Vector2 targetPosition;
    private bool movingLeft = true;
    private Transform childTransform;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        targetPosition = startPosition - Vector2.right * distance;
        Debug.Log(startPosition.x);
        Debug.Log(targetPosition.x);

        childTransform = transform.GetChild(0); 
    }

    // Update is called once per frame
    void Update()
    {
        // Move the enemy to the left until it reaches target position
        if (movingLeft)
        {
            rb.velocity = new Vector2(-speed, rb.velocity.y);
            if (transform.position.x <= targetPosition.x)
            {
                targetPosition = startPosition;
                FlipSprite();
                movingLeft = false;
            }
        }
        // Move the enemy to the right until it reaches starting position
        else
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
            if (transform.position.x >= targetPosition.x)
            {
                targetPosition = startPosition - Vector2.right * distance;
                FlipSprite();
                movingLeft = true;
            }
        }

        // Move parent object to match child's position
        transform.position = childTransform.position;
    }

    // Flips the sprite facing
    void FlipSprite()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
}
