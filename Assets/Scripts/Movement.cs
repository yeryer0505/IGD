using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float dashSpeed = 20f; // Speed of the dash
    public float dashTime = 0.2f; // Duration of the dash

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private int jumpCount = 0;
    private bool hasDashed = false; // Track if the player has dashed
    private float lastHorizontalInput = 0; // Track the last direction of horizontal input

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput != 0)
        {
            lastHorizontalInput = moveInput; // Update last direction based on input
        }

        Move(moveInput);
        Jump();
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            StartCoroutine(Dash());
        }
    }

    void Move(float moveInput)
    {
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded || jumpCount < 2)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                isGrounded = false;
                jumpCount++;
            }
        }
    }

    IEnumerator Dash()
    {
        if (!isGrounded && !hasDashed)
        {
            float startTime = Time.time; // Time when the dash starts
            while (Time.time < startTime + dashTime)
            {
                rb.velocity = new Vector2(dashSpeed * lastHorizontalInput, rb.velocity.y);
                yield return null; // Wait for the next frame
            }

            hasDashed = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpCount = 0; // Reset the jump count when the player touches the ground
            hasDashed = false; // Reset the dash ability when the player touches the ground
        }
    }
}
