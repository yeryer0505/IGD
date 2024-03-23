using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarBehaviour : MonoBehaviour
{
    public float speed = 15f;
    public float distance = 30f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private Vector2 targetPosition;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        targetPosition = startPosition - Vector2.right * distance;
    }

    // Update is called once per frame
    void Update()
    {
        // Move the car to the left until it reaches target position
        rb.velocity = new Vector2(-speed, rb.velocity.y);
        if (transform.position.x <= targetPosition.x)
        {
            transform.position = startPosition; // Teleport car back to start position
        }
    }
}
