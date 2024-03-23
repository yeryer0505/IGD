using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float dashSpeed = 20f; // Speed of the dash
    public float dashTime = 0.2f; // Duration of the dash

    // Speed boost variables
    private float originalMoveSpeed;
    private float originalJumpForce;
    private float originalDashSpeed;


    private bool speedBoostActive = false; // Track if the speed boost is active

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private int jumpCount = 0;
    private bool hasDashed = false; // Track if the player has dashed
    private float lastHorizontalInput = 0; // Track the last direction of horizontal input

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Store original values
        originalMoveSpeed = moveSpeed;
        originalJumpForce = jumpForce;
        originalDashSpeed = dashSpeed;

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
    public void ApplySpeedBoost(float duration)
    {
        if (!speedBoostActive)
        {
            // 1.5x the player's movement capabilities
            speedBoostActive = true;
            moveSpeed *= 1.5f;
            jumpForce *= 1.5f;
            dashSpeed *= 1.5f;


            // Start coroutine to end the boost after the duration
            StartCoroutine(EndSpeedBoost(duration));
        }
    }

        IEnumerator EndSpeedBoost(float duration)
        {
            yield return new WaitForSeconds(duration);

            // Revert to original speeds after the boost ends
            moveSpeed = originalMoveSpeed;
            jumpForce = originalJumpForce;
            dashSpeed = originalDashSpeed;
            speedBoostActive = false;
        }
    }
