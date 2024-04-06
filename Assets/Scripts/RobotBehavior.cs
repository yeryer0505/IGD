using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotBehavior : MonoBehaviour
{
    public Collider2D bodyCollider; // Assign in the inspector.
    public Collider2D headCollider; // Assign in the inspector, set as a trigger.
    public float moveSpeed = 2f; // Movement speed of the robot.
    public float moveDistance = 3f; // Distance from the starting point the robot moves before turning around.
    public Animator animator; // Assign in the inspector.
    private Vector2 startPos;
    private bool movingLeft = true;

    void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        MoveBackAndForth();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider == bodyCollider && collision.gameObject.name == "Player")
        {
            Debug.Log("Player has collided with the robot's body.");
            Movement playerScript = collision.gameObject.GetComponent<Movement>();
            playerScript.Die(); // Kills Player
        }

        if (collision.otherCollider == headCollider && collision.gameObject.name == "Player")
        {
            Debug.Log("Player has collided with the robot's head.");
            animator.SetTrigger("Destroy"); // Triggers the destroy animation
            Destroy(gameObject,0.3f); // Destroys the robot.
        }

    }

    void MoveBackAndForth()
    {
        // Determine current position and move distance from the start position.
        float move = movingLeft ? -moveSpeed * Time.deltaTime : moveSpeed * Time.deltaTime;
        transform.Translate(move, 0, 0);

        // Check if the robot has moved beyond its allowed distance.
        if (Mathf.Abs(transform.position.x - startPos.x) >= moveDistance)
        {
            // Change direction and flip the robot.
            movingLeft = !movingLeft;
            FlipRobot();
        }
    }

    void FlipRobot()
    {
        // Flip the robot's orientation by scaling it in the opposite direction.
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
}
