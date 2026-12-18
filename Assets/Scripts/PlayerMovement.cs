using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 3f;
    public float smoothTime = 0.1f;

    private Rigidbody2D rigidBody2D;
    private Vector2 moveDirection;
    private Vector2 currentVelocity;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.W)) moveY += 1f;
        if (Input.GetKey(KeyCode.S)) moveY -= 1f;
        if (Input.GetKey(KeyCode.D)) moveX += 1f;
        if (Input.GetKey(KeyCode.A)) moveX -= 1f;

        moveDirection = new Vector2(moveX, moveY).normalized;
    }

    private void FixedUpdate()
    {
        Vector2 targetVelocity = moveDirection * speed;
        Vector2 smoothedVelocity = Vector2.SmoothDamp(rigidBody2D.linearVelocity,targetVelocity, ref currentVelocity,smoothTime);

        rigidBody2D.linearVelocity = smoothedVelocity;
    }
}